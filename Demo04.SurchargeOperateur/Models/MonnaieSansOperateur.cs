namespace Demo04.SurchargeOperateur.Models;

// le suffixe SansOperateur c'est juste pour la démo
// c'est la même classe que Monnaie mais sans les opérateurs == et !=
internal class MonnaieSansOperateur
{
    public string Devise { get; set; }

    public decimal Valeur { get; set; }
}
