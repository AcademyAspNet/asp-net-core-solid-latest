namespace InversionOfControlAndDependencyInjection
{
    // Single Responsibility Principle (SRP)
    // Принцип единственной ответственности

    // Плохой пример:

    class Invoice_BadSolution
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        public string GenerateDocument()
        {
            return $"Документ по Invoice с ID: {Id}";
        }

        public void SendEmail(string email)
        {
            // Отправляем invoice по почте
        }

        public void SaveToDatabase()
        {
            // Сохраняем в базе данных
        }
    }

    // Хороший пример:

    class Invoice
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    class InvoiceDocumentGenerator
    {
        public string Generate(Invoice invoice)
        {
            return $"Документ по Invoice с ID: {invoice.Id}";
        }
    }

    class EmailService
    {
        public void SendInvoiceEmail(Invoice invoice, string email)
        {
            Console.WriteLine($"Отправляем данные Invoice ({invoice.Id}) на email-адрес: {email}");
        }
    }

    class InvoiceRepository_GoodSolution
    {
        public void Save(Invoice invoice)
        {
            Console.WriteLine($"Отправляем данные Invoice ({invoice.Id}) в базу данных");
        }
    }

    // Open-Closed Principle (OCP)
    // Принцип открытости/закрытости

    // Плохой пример:

    class ReportGenerator
    {
        public string GenerateReport(Invoice invoice, string reportType)
        {
            if (reportType == "PDF")
                return "Отчет в PDF формате";

            if (reportType == "Excel")
                return "Отчет в формате Microsoft Excel";

            if (reportType == "Word")
                return "Отчет в формате Microsoft Word";

            if (reportType == "XML")
                return "Отчет в формате XML";

            if (reportType == "JSON")
                return "Отчет в формате JSON";

            throw new ArgumentException("Unknown report type");
        }
    }

    // Хороший пример:

    interface IInvoiceReportGenerator
    {
        string Generate(Invoice invoice);
    }

    class PdfInvoiceReportGenerator : IInvoiceReportGenerator
    {
        public string Generate(Invoice invoice)
        {
            return "Отчет в PDF формате";
        }
    }

    class ExcelInvoiceReportGenerator : IInvoiceReportGenerator
    {
        public string Generate(Invoice invoice)
        {
            return "Отчет формате Microsoft Excel";
        }
    }

    class WordInvoiceReportGenerator : IInvoiceReportGenerator
    {
        public string Generate(Invoice invoice)
        {
            return "Отчет в формате Microsoft Word";
        }
    }

    // Liskov Substitution Principle (LSP)
    // Принцип подстановки Барбары Лисков

    class Rectangle_BadSolution
    {
        protected int _width;
        protected int _height;

        public int GetWidth()
        {
            return _width;
        }

        public virtual void SetWidth(int width)
        {
            _width = width;
        }

        public int GetHeight()
        {
            return _height;
        }

        public virtual void SetHeight(int height)
        {
            _height = height;
        }

        public int GetArea()
        {
            return _width * _height;
        }
    }

    class Square_BadSolution : Rectangle_BadSolution
    {
        public override void SetWidth(int width)
        {
            _width = width;
            _height = width;
        }

        public override void SetHeight(int height)
        {
            _width = height;
            _height = height;
        }
    }

    // Хороший пример:

    interface IShape
    {
        int GetArea();
    }

    class Rectangle : IShape
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public int GetArea()
        {
            return Width * Height;
        }
    }

    class Square : IShape
    {
        public int Side { get; set; }

        public int GetArea()
        {
            return Side * Side;
        }
    }

    // Interface Segregation Principle (ISP)
    // Принцип разделения интерфейсов

    // Плохой пример:

    interface IWorker
    {
        void Work();
        void Eat();
        void Sleep();
    }

    class HumanWorker_BadSolution : IWorker
    {
        public void Eat()
        {
            // Человек кушает
        }

        public void Sleep()
        {
            // Человек спит
        }

        public void Work()
        {
            // Человек работает
        }
    }

    class RobotWorker_BadSolution : IWorker
    {
        public void Eat()
        {
            throw new NotImplementedException();
        }

        public void Sleep()
        {
            throw new NotImplementedException();
        }

        public void Work()
        {
            // Робот работает
        }
    }

    // Хороший пример:

    interface IWorkable
    {
        void Work();
    }

    interface IEatable
    {
        void Eat();
    }

    interface ISleepable
    {
        void Sleep();
    }

    class HumanWorker : IEatable, ISleepable, IWorkable
    {
        public void Eat()
        {
            // Человек кушает
        }

        public void Sleep()
        {
            // Человек спит
        }

        public void Work()
        {
            // Человек работает
        }
    }

    class RobotWorker : IWorkable
    {
        public void Work()
        {
            // Робот работает
        }
    }

    // Dependency Inversion Principle (DIP)
    // Принцип инверсии зависимостей

    // Плохой пример:

    class SqliteConnection_BadSolution
    {
        public void Connect()
        {
            // ...
        }
    }

    class SqlServerConnection_BadSolution
    {
        public void Connect()
        {
            // ...
        }
    }

    class InvoiceSaver_BadSolution
    {
        public void SaveToDatabase(Invoice invoice, SqliteConnection_BadSolution connection)
        {
            connection.Connect();
            // ...
        }
    }

    // Хороший пример:

    interface IDbConnection
    {
        void Connect();
    }

    class SqliteConnection : IDbConnection
    {
        public void Connect()
        {
            // ...
        }
    }

    class SqlServerConnection : IDbConnection
    {
        public void Connect()
        {
            // ...
        }
    }

    class InvoiceSaver
    {
        public void SaveToDatabase(Invoice invoice, IDbConnection connection)
        {
            connection.Connect();
            // ...
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            Invoice invoice = new Invoice()
            {
                Id = 1,
                CreatedAt = DateTime.UtcNow
            };

            //EmailService emailService = new EmailService();
            //emailService.SendInvoiceEmail(invoice, "такой-то@адрес.ru");

            //InvoiceRepository invoiceRepository = new InvoiceRepository();
            //invoiceRepository.Save(invoice);

            //IInvoiceReportGenerator reportGenerator = new WordInvoiceReportGenerator();
            //string report = reportGenerator.Generate(invoice);

            //Console.WriteLine(report);

            //Rectangle rectangle = new Rectangle();
            //rectangle.SetWidth(10);
            //rectangle.SetHeight(20);

            //Console.WriteLine($"Площадь прямоугольника: {rectangle.GetArea()}");

            //Square square = new Square();
            //square.SetWidth(10);

            //Console.WriteLine($"Площадь квадрата: {square.GetArea()}");

            //Rectangle_BadSolution rectangle = new Square_BadSolution();
            //CalculateAndPrintArea(rectangle);

            //IShape shape = new Rectangle() { Width = 10, Height = 20 };
            //Console.WriteLine($"Площадь фигуры: {shape.GetArea()}");

            //ISleepable worker = new RobotWorker();
            //worker.Sleep();

            IDbConnection connection = new SqlServerConnection();

            InvoiceSaver invoiceSaver = new InvoiceSaver();
            invoiceSaver.SaveToDatabase(invoice, connection);
        }

        //private static void CalculateAndPrintArea(Rectangle_BadSolution rectangle)
        //{
        //    rectangle.SetWidth(10);
        //    rectangle.SetHeight(20);

        //    int area = rectangle.GetArea();
        //    Console.WriteLine($"Площадь прямоугольника: {rectangle.GetArea()}");
        //}
    }
}
