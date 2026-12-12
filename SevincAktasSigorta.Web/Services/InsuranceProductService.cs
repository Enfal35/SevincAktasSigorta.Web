using SevincAktasSigorta.Web.Models;

namespace SevincAktasSigorta.Web.Services;

public class InsuranceProductService : IInsuranceProductService
{
    private readonly IReadOnlyList<InsuranceProduct> _products =
        new List<InsuranceProduct>
        {
            new()
            {
                Slug = "trafik-sigortasi",
                Category = "ARAÇ",
                Title = "Trafik Sigortası",
                Summary = "Aracınız için trafik sigortası tekliflerini "
                    + "birlikte değerlendirelim.",
                DiscussionTopics = new[]
                {
                    "Yeni poliçe veya yenileme ihtiyacınız",
                    "Tekliflerin fiyatları ve ödeme seçenekleri",
                    "Poliçenin başlangıç ve bitiş tarihleri"
                }
            },
            new()
            {
                Slug = "kasko-sigortasi",
                Category = "ARAÇ",
                Title = "Kasko Sigortası",
                Summary = "Aracınız ve kullanım alışkanlıklarınız için "
                    + "uygun kasko seçeneklerini inceleyelim.",
                DiscussionTopics = new[]
                {
                    "Aracınız ve kullanım şekliniz",
                    "Beklediğiniz teminatlar ve ek hizmetler",
                    "Servis seçenekleri, muafiyetler ve limitler"
                }
            },
            new()
            {
                Slug = "konut-sigortasi",
                Category = "EV",
                Title = "Konut Sigortası",
                Summary = "Eviniz ve eşyalarınız için sigorta "
                    + "ihtiyaçlarınızı birlikte belirleyelim.",
                DiscussionTopics = new[]
                {
                    "Konutunuzun özellikleri",
                    "Bina ve eşya için güvence beklentileriniz",
                    "Tekliflerdeki limitler ve istisnalar"
                }
            },
            new()
            {
                Slug = "dask",
                Category = "EV",
                Title = "DASK",
                Summary = "Zorunlu Deprem Sigortası başvuru ve "
                    + "yenileme işlemleriniz için bize ulaşın.",
                DiscussionTopics = new[]
                {
                    "Konut ve adres bilgileriniz",
                    "Mevcut poliçenizin yenileme tarihi",
                    "Başvuru için gerekli bilgiler"
                }
            },
            new()
            {
                Slug = "saglik-sigortalari",
                Category = "SAĞLIK",
                Title = "Sağlık Sigortaları",
                Summary = "Özel ve tamamlayıcı sağlık sigortası "
                    + "seçeneklerini ihtiyaçlarınıza göre inceleyelim.",
                DiscussionTopics = new[]
                {
                    "Sağlık sigortasından beklentileriniz",
                    "Hastane ağı ve kullanım koşulları",
                    "Başvuru koşulları, limitler ve istisnalar"
                }
            },
            new()
            {
                Slug = "is-yeri-sigortasi",
                Category = "İŞLETME",
                Title = "İş Yeri Sigortası",
                Summary = "İşletmenizin faaliyetlerine uygun "
                    + "sigorta seçeneklerini değerlendirelim.",
                DiscussionTopics = new[]
                {
                    "İşletmenizin faaliyet alanı",
                    "İş yeri, ekipman ve stok bilgileriniz",
                    "İhtiyaç duyduğunuz teminatlar ve limitler"
                }
            }
        }.AsReadOnly();

    public IReadOnlyList<InsuranceProduct> GetAll()
    {
        return _products;
    }

    public InsuranceProduct? GetBySlug(string slug)
    {
        return _products.FirstOrDefault(product =>
            string.Equals(
                product.Slug,
                slug,
                StringComparison.OrdinalIgnoreCase));
    }
}