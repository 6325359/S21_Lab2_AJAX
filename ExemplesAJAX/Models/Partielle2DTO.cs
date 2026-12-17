namespace ExemplesAJAX.Models
{
    // =====================================================================
    // S21 Labo 2 - PARTIE 2 : Classe de transfert de données (DTO)
    // Sert à transporter les valeurs envoyées par l'appel AJAX $.get
    // vers le contrôleur HomeController, puis vers la vue Partielle2.cshtml
    // =====================================================================
    public class Partielle2DTO
    {
        // Nombre de paragraphes <p> à générer (reçoit la propriété JS "qty")
        public int Qty { get; set; }

        // Texte à répéter dans chaque paragraphe (reçoit la propriété JS "texte")
        // Initialisé à string.Empty pour éviter l'avertissement de nullabilité (.NET 8)
        public string Texte { get; set; } = string.Empty;
    }
}
