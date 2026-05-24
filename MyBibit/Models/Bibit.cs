namespace MyBibit.Models
{
    public class Bibit
    {
        public int IdBibit { get; set; }
        public string NamaBibit { get; set; } = "";
        public string Jenis { get; set; } = "";
        public int Harga { get; set; }
        public int Stok { get; set; }
    }
}