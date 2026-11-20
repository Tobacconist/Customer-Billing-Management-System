using System.ComponentModel.DataAnnotations;

namespace TalimatApp
{
    public class Abone
    {
        [Key]
        public int AboneNo { get; set; }
        public string Name { get; set; } = "";
        public int KurumKodu { get; set; }
        public bool Fatura { get; set; }
        public bool Talimat { get; set; }
    }
}
