using Dapper;
using Domain.Models;

namespace Framework.Extensions;

public static class BrandExtension
{
    public static DynamicParameters ToBrandDynamicParameters(this BrandModel brand)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@BrandId", brand.BrandId);
        parameters.Add("@BrandName", brand.BrandName);
        parameters.Add("@Category", brand.Category);
        parameters.Add("@Country", brand.Country);
        parameters.Add("@YearEstablished", brand.YearEstablished);
        return parameters;
    }

    public static DynamicParameters ToCreateBrandDynamicParameters(this BrandModel brand)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@BrandName", brand.BrandName);
        parameters.Add("@Category", brand.Category);
        parameters.Add("@Country", brand.Country);
        parameters.Add("@YearEstablished", brand.YearEstablished);
        return parameters;
    }

    public static DynamicParameters ToDeleteBrandDynamicParameters(int brandId)
    {
        var parameters = new DynamicParameters();
        parameters.Add("@BrandId", brandId);
        return parameters;
    }
}
