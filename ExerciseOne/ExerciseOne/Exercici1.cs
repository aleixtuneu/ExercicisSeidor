/* Exercici 1
Crear dues classes amb les següents propietats: -Customer:
o CardCode: codi client alfanumèric.
o CardName: nom client alfanumèric.
o ZipCode: codi alfanumèric. -Invoice:
o DocNum: número document enter
o DocDate: data document.
o DocTotal: total document decimal.
o CardCode: codi client alfanumèric.
o IsPaid: booleà per indicar si la factura s’ha pagat o no.

L’exercici estarà format per diferents parts on configurarem llistes de clients i factures i veurem com
gestionar-les: -Part 1: Inicialitzar una llista de 3 clients i 5 factures relacionades amb aquests clients.
Implementarem 2 mètodes, un per retornar una llista de clients i l’altre per retornar una llista
de factures. - Part 2: Crear una funció que donada una llista de clients i una llista de factures, agrupi les
factures de cada client i imprimeixi el següent:
o Client CardName  Factura DocNum: DocTotal € a data DocDate  ... (aquí indicar resta de factures)  Total: yyy on yyy sigui la suma del DocTotal - Part 3: Crear una funció que donada una llista de clients i una llista de factures, filtri les
factures que no s’han pagat (IsPaid) amb data anterior al dia d’avui. Cal llistar les dades
següents ordenades per data de forma ascendent:
o Factures vençudes:  Factura DocNum: DocTotal € - Client: CardName – Data: DocDate  ... - Part 4: Validacions dades mestres a controlar durant l’execució dels processos anteriors.
o Assegurar que un client tingui codi i nom, que no vingui buit.

o Assegurar que el número de document vingui informat i que l’import de la factura
sigui superior a 0.
o Assegurar que les factures tinguin un client que existeixi a la llista de clients.
o Si un procés no retorna resultats controlar-ho. */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicisSeidor
{
    public class Exercici1
    {
        public static void Execute()
        {
            Console.WriteLine("EXERCICI 1: ");

            // Part1: Obtenir dades
            var customers = GetInitialCustomers();
            var invoices = GetInitialInvoices();

            // Part4: Validació
            var errors = GetValidationErrors(customers, invoices);

            if (errors.Any())
            {
                ShowErrors(errors);
            }
            else
            {
                ProcessInformation(customers, invoices);
            }

            Console.WriteLine("FI DE L'EXERCICI 1.");
            Console.WriteLine();
        }

        public static void ProcessInformation(List<Customer> customers, List<Invoice> invoices)
        {
            // Part2: Agrupació
            ShowInvoicesGroupByClient(customers, invoices);

            Console.WriteLine(new string('-', 30)); //

            // Part3: Filtre de vençudes
            ShowOverdueInvoices(customers, invoices);
        }

        // Retornar llista de clients
        public static List<Customer> GetInitialCustomers()
        {
            return new List<Customer>
            {
                new Customer { CardCode = "C001", CardName = "Client Un S.L.", ZipCode = "08001" },
                new Customer { CardCode = "C002", CardName = "Tecnologies avançades", ZipCode = "17002" },
                new Customer { CardCode = "C003", CardName = "Distribuïdora Global", ZipCode = "25003" }
            };
        }

        // Retornar llista de factures
        public static List<Invoice> GetInitialInvoices()
        {
            return new List<Invoice>
            {
                new Invoice { DocNum = 101, DocDate = DateTime.Today.AddDays(-10), DocTotal = 150.25f, CardCode = "C01", IsPaid = true },
                new Invoice { DocNum = 102, DocDate = DateTime.Today.AddDays(-5), DocTotal = 300.00f, CardCode = "C01", IsPaid = false },
                new Invoice { DocNum = 103, DocDate = DateTime.Today.AddDays(-2), DocTotal = 1250.50f, CardCode = "C02", IsPaid = false },
                new Invoice { DocNum = 104, DocDate = DateTime.Today.AddDays(1), DocTotal = 45.00f, CardCode = "C03", IsPaid = false },
                new Invoice { DocNum = 105, DocDate = DateTime.Today.AddDays(-20), DocTotal = 500.00f, CardCode = "C02", IsPaid = false },
            };
        }

        // Agrupacions i sumatoris
        public static void ShowInvoicesGroupByClient(List<Customer> customers, List<Invoice> invoices)
        {
            Console.WriteLine("Part 2: Factures per Client");

            foreach (var customer in customers)
            {
                var customerInvoices = invoices.Where(i => i.CardCode == customer.CardCode).ToList();

                Console.WriteLine($"Client: {customer.CardName}");

                if (customerInvoices.Any())
                {
                    customerInvoices.ForEach(invoice => Console.WriteLine($"Factura {invoice.DocNum}: {invoice.DocTotal}€ a data {invoice.DocDate:dd/MM/yyyy}"));

                    float total = customerInvoices.Sum(i => i.DocTotal);

                    Console.WriteLine($"Total: {total} €");
                }
                else
                {
                    Console.WriteLine("No hi ha factures registrades.");
                }
            }
        }

        // Filtrar i ordenar
        public static void ShowOverdueInvoices(List<Customer> customers, List<Invoice> invoices)
        {
            Console.WriteLine("Part 3: Factures vençudes");

            var today = DateTime.Today;
            var overdueInvoices = invoices.Where(i => !i.IsPaid && i.DocDate < today)
                .OrderBy(i => i.DocDate).ToList();

            if (overdueInvoices.Any())
            {
                Console.WriteLine("Factures vençudes");

                foreach (var invoice in overdueInvoices)
                {
                    var client = customers.First(c => c.CardCode == invoice.CardCode);

                    Console.WriteLine($"Factura {invoice.DocNum}: {invoice.DocTotal} € - Client: {client.CardName} - Data: {invoice.DocDate:dd/MM/yyyy}");
                }
            }
            else
            {
                Console.WriteLine("No hi ha cap factura vençuda.");
            }
        }

        // Part 4: Validacions
        public static List<string> GetValidationErrors(List<Customer> customers, List<Invoice> invoices)
        {
            var errors = new List<string>();

            // Validació clients
            foreach (var client in customers)
            {
                if (string.IsNullOrWhiteSpace(client.CardCode))
                {
                    errors.Add($"Client amb ID {customers.IndexOf(client)} no té codi.");
                }

                if (string.IsNullOrWhiteSpace(client.CardName))
                {
                    errors.Add($"El client {client.CardCode} no té nom.");
                }

                // Validar factures
                foreach (var invoice in invoices)
                {
                    if (invoice.DocNum <= 0)
                    {
                        errors.Add($"Número de document invàlid a la factura amb import {invoice.DocTotal}.");
                    }

                    if (invoice.DocTotal <= 0)
                    {
                        errors.Add($"L'import de la factura {invoice.DocNum} ha de ser superior a 0.");
                    }

                    if (!customers.Any(c => c.CardCode == invoice.CardCode))
                    {
                        errors.Add($"La factura {invoice.DocNum} fa referència a un client inexistent ({invoice.CardCode}).");
                    }
                }
            }

            return errors;
        }

        public static void ShowErrors(List<string> errors)
        {
            Console.WriteLine("Errors de validació:");

            foreach (var error in errors)
            {
                Console.WriteLine($"Error: {error}");
            }
        }
    }
}
