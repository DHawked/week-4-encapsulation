using System;

namespace EncapsulationExample
{
    public class Car
    {
        // Public properties for Marka, Model, Renk
        public string Marka { get; set; }
        public string Model { get; set; }
        public string Renk { get; set; }
        
        // Private field for Kapı Sayısı (encapsulation)
        private int _kapiSayisi;
        
        // Public property for Kapı Sayısı with encapsulation
        public int KapiSayisi
        {
            get { return _kapiSayisi; }
            set
            {
                // Validation: Only allow 2 or 4 doors
                if (value == 2 || value == 4)
                {
                    _kapiSayisi = value;
                }
                else
                {
                    // Show warning message and set to -1 for invalid values
                    Console.WriteLine($"Uyarı: Kapı sayısı sadece 2 veya 4 olabilir! Girilen değer: {value}");
                    Console.WriteLine("Kapı sayısı -1 olarak ayarlandı.");
                    _kapiSayisi = -1;
                }
            }
        }
        
        // Constructor
        public Car(string marka, string model, string renk, int kapiSayisi)
        {
            Marka = marka;
            Model = model;
            Renk = renk;
            KapiSayisi = kapiSayisi; // This will trigger the validation
        }
        
        // Method to display car information
        public void BilgileriGoster()
        {
            Console.WriteLine($"Araba Bilgileri:");
            Console.WriteLine($"Marka: {Marka}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Renk: {Renk}");
            Console.WriteLine($"Kapı Sayısı: {KapiSayisi}");
            Console.WriteLine("-------------------");
        }
    }
}
