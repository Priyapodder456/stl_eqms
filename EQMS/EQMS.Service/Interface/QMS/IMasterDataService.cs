namespace EQMS.Service.Interface.QMS
{
    public interface IMasterDataService
    {
        Task<string> GetBrands();

        Task<string> GetProducts();

        Task<string> GetProductByBrandId(string id);

        Task<string> GetComplainNature();
        Task<string> GetNatureOfChange();

        Task<string> GetManufacturingSites();
    }
}