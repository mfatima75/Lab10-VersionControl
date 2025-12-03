using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace CoffeeBotServer
{
    class Program
    {

        static readonly Dictionary<string, int> Menu = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            {"latte", 450},
            {"cappuccino", 400},
            {"americano", 350},
            {"espresso", 300},
            {"mocha", 500},
            {"black", 250}
        };

        static TcpListener listener;
        static bool isRunning = true;

        static void Main(string[] args)
        {
            int port = 8888;
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"CoffeeBot Server started on port {port}.");
            Console.WriteLine("Press Ctrl+C to stop server.");


            while (isRunning)
            {
                try
                {
                    var client = listener.AcceptTcpClient();
                    Console.WriteLine("New client connected: " + client.Client.RemoteEndPoint);

                    var t = new Thread(HandleClient) { IsBackground = true };
                    t.Start(client);
                }
                catch (SocketException se)
                {
                    Console.WriteLine("SocketException: " + se.Message);
                    break;
                }
            }

            listener.Stop();
        }


        class ClientState
        {
            public TcpClient TcpClient { get; set; }
            public Dictionary<string, int> Cart { get; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        static void HandleClient(object state)
        {
            var tcp = (TcpClient)state;
            var clientState = new ClientState { TcpClient = tcp };
            try
            {
                using (var ns = tcp.GetStream())
                using (var reader = new StreamReader(ns))
                using (var writer = new StreamWriter(ns) { AutoFlush = true })
                {
                    writer.WriteLine("CoffeeBot >> Hello! Welcome to CoffeeBot. Type 'menu' to view items, 'order <item>' to add, 'cart' to view cart, 'checkout' to finish.");

                    while (true)
                    {
                        string line = reader.ReadLine();
                        if (line == null) break;
                        Console.WriteLine($"[{tcp.Client.RemoteEndPoint}] Client: {line}");
                        string response = ProcessClientMessage(line, clientState);

                        foreach (var respLine in response.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
                            writer.WriteLine("CoffeeBot >> " + respLine);
                    }
                }
            }
            catch (IOException)
            {
                Console.WriteLine("Client disconnected abruptly: " + tcp.Client.RemoteEndPoint);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                tcp.Close();
                Console.WriteLine("Connection closed: " + tcp.Client.RemoteEndPoint);
            }
        }

        static string ProcessClientMessage(string message, ClientState clientState)
        {
            if (string.IsNullOrWhiteSpace(message)) return "I didn't get that. Type 'menu' to view items.";

            message = message.Trim();
            var lower = message.ToLowerInvariant();


            if (lower == "menu" || lower == "show menu")
            {
                var lines = "Menu:";
                foreach (var item in Menu)
                {
                    lines += $"\n- {item.Key} : Rs {item.Value}";
                }
                lines += "\nTo order: type 'order <item>' (e.g. order latte)";
                return lines;
            }


            if (lower == "cart" || lower == "show cart")
            {
                if (clientState.Cart.Count == 0) return "Your cart is empty. Type 'menu' to view items.";
                int total = 0;
                string lines = "Your cart:";
                foreach (var kv in clientState.Cart)
                {
                    int price = Menu.ContainsKey(kv.Key) ? Menu[kv.Key] : 0;
                    int sub = price * kv.Value;
                    total += sub;
                    lines += $"\n- {kv.Key} x{kv.Value} = Rs {sub}";
                }
                lines += $"\nTotal: Rs {total}\nType 'checkout' to place the order or 'clear' to empty the cart.";
                return lines;
            }


            if (lower == "clear")
            {
                clientState.Cart.Clear();
                return "Cart cleared.";
            }

            if (lower == "checkout")
            {
                if (clientState.Cart.Count == 0) return "Your cart is empty. Add items before checkout.";
                int total = 0;
                string receipt = "ORDER RECEIPT:";
                foreach (var kv in clientState.Cart)
                {
                    int price = Menu.ContainsKey(kv.Key) ? Menu[kv.Key] : 0;
                    int sub = price * kv.Value;
                    total += sub;
                    receipt += $"\n- {kv.Key} x{kv.Value} = Rs {sub}";
                }
                receipt += $"\nTOTAL: Rs {total}";
                receipt += $"\nThank you! Your order will be ready in ~10 minutes.";
                clientState.Cart.Clear();
                return receipt;
            }


            if (lower.StartsWith("order "))
            {
                string rest = lower.Substring("order ".Length).Trim();
                return TryAddOrder(rest, clientState);
            }


            foreach (var item in Menu.Keys)
            {
                if (lower.Contains(item))
                {

                    int qty = 1;

                    var tokens = lower.Split(new[] { ' ', ',', '.' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < tokens.Length; i++)
                    {
                        if (tokens[i] == item)
                        {
                            if (i + 1 < tokens.Length && int.TryParse(tokens[i + 1], out int n)) qty = Math.Max(1, n);
                            else if (i - 1 >= 0 && int.TryParse(tokens[i - 1], out int m)) qty = Math.Max(1, m);
                            break;
                        }
                    }

                    if (!clientState.Cart.ContainsKey(item)) clientState.Cart[item] = 0;
                    clientState.Cart[item] += qty;
                    int price = Menu[item];
                    return $"Added {qty} x {item} to cart. Subtotal for this item: Rs {price * qty}. Type 'cart' to view cart.";
                }
            }


            if (lower.Contains("hi") || lower.Contains("hello"))
                return "Hello! Type 'menu' to see our items or 'order <item>' to add to cart.";

            return "Sorry, I didn't understand that. Type 'menu' to see available items or 'cart' to view your cart.";
        }

        static string TryAddOrder(string rest, ClientState clientState)
        {
            if (string.IsNullOrWhiteSpace(rest)) return "Please specify an item after 'order'. Example: order latte";


            var tokens = rest.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string item = null;
            int qty = 1;
            foreach (var t in tokens)
            {
                if (Menu.ContainsKey(t))
                {
                    item = t;
                    break;
                }
            }
            if (item == null)
            {

                foreach (var t in tokens)
                {
                    var cleaned = t.Trim(',', '.', '!', '?');
                    if (Menu.ContainsKey(cleaned))
                    {
                        item = cleaned;
                        break;
                    }
                }
            }


            foreach (var t in tokens)
            {
                if (int.TryParse(t, out int n))
                {
                    qty = Math.Max(1, n);
                    break;
                }
            }

            if (item == null) return $"I couldn't find that item in the menu. Type 'menu' to see available items.";

            if (!clientState.Cart.ContainsKey(item)) clientState.Cart[item] = 0;
            clientState.Cart[item] += qty;
            int price = Menu[item];
            return $"Added {qty} x {item} to cart. Price: Rs {price * qty}.";
        }
    }
}
