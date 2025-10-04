using System;

namespace EncapsulationExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Encapsulation Örneği - Araba Sınıfı ===\n");
            
            // Test 1: Valid door count (2 doors)
            Console.WriteLine("Test 1: Geçerli kapı sayısı (2 kapı)");
            Car araba1 = new Car("Toyota", "Corolla", "Beyaz", 2);
            araba1.BilgileriGoster();
            
            // Test 2: Valid door count (4 doors)
            Console.WriteLine("Test 2: Geçerli kapı sayısı (4 kapı)");
            Car araba2 = new Car("Honda", "Civic", "Siyah", 4);
            araba2.BilgileriGoster();
            
            // Test 3: Invalid door count (3 doors)
            Console.WriteLine("Test 3: Geçersiz kapı sayısı (3 kapı)");
            Car araba3 = new Car("BMW", "3 Series", "Mavi", 3);
            araba3.BilgileriGoster();
            
            // Test 4: Invalid door count (5 doors)
            Console.WriteLine("Test 4: Geçersiz kapı sayısı (5 kapı)");
            Car araba4 = new Car("Mercedes", "E-Class", "Kırmızı", 5);
            araba4.BilgileriGoster();
            
            // Test 5: Invalid door count (1 door)
            Console.WriteLine("Test 5: Geçersiz kapı sayısı (1 kapı)");
            Car araba5 = new Car("Fiat", "500", "Sarı", 1);
            araba5.BilgileriGoster();
            
            // Test 6: Changing door count after object creation
            Console.WriteLine("Test 6: Nesne oluşturulduktan sonra kapı sayısını değiştirme");
            Car araba6 = new Car("Volkswagen", "Golf", "Gri", 4);
            Console.WriteLine("Başlangıçta:");
            araba6.BilgileriGoster();
            
            Console.WriteLine("Kapı sayısını 6'ya değiştirme:");
            araba6.KapiSayisi = 6; // This will trigger validation
            araba6.BilgileriGoster();
            
            Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
