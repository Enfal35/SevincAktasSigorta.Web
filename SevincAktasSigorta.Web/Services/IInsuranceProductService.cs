using SevincAktasSigorta.Web.Models;

namespace SevincAktasSigorta.Web.Services;

public interface IInsuranceProductService
{
    IReadOnlyList<InsuranceProduct> GetAll();

    InsuranceProduct? GetBySlug(string slug);
}