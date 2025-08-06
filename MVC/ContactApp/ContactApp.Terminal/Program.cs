using ContactApp.Terminal.Entities;

namespace ContactApp.Terminal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ContactsContext context = new ContactsContext();
            var query = context.Kontakts;
            foreach (var contact in query)
            {
                Console.WriteLine($"{contact.Förnamn} {contact.Efternamn}");
            }
        }
    }
}
