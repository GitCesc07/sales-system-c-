using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer
{
    public class EPermissions
    {
        public int Id { get; set; }
        public bool CompanyView { get; set; }
        public bool CompanyCreate { get; set; }
        public bool CompanyUpdate { get; set; }
        public bool UsersView { get; set; }
        public bool UsersCreate { get; set; }
        public bool UsersUpdate { get; set; }
        public bool UsersDelete { get; set; }
        public bool BrandsView { get; set; }
        public bool BrandsCreate { get; set; }
        public bool BrandsUpdate { get; set; }
        public bool BrandsDelete { get; set; }
        public bool CategoriesView { get; set; }
        public bool CategoriesCreate { get; set; }
        public bool CategoriesUpdate { get; set; }
        public bool CategoriesDelete { get; set; }
        public bool StoreView { get; set; }
        public bool StoreCreate { get; set; }
        public bool StoreUpdate { get; set; }
        public bool StoreDelete { get; set; }
        public bool UnitOfMeasurementView { get; set; }
        public bool UnitOfMeasurementCreate { get; set; }
        public bool UnitOfMeasurementUpdate { get; set; }
        public bool UnitOfMeasurementDelete { get; set; }
        public bool MethodPaymentView { get; set; }
        public bool MethodPaymentCreate { get; set; }
        public bool MethodPaymentUpdate { get; set; }
        public bool MethodPaymentDelete { get; set; }
        public bool DollarExchangeRateView { get; set; }
        public bool DollarExchangeRateCreate { get; set; }
        public bool DollarExchangeRateUpdate { get; set; }
        public bool DollarExchangeRateDelete { get; set; }
        public bool ProductsView { get; set; }
        public bool ProductsCreate { get; set; }
        public bool ProductsUpdate { get; set; }
        public bool ProductsDelete { get; set; }
        public bool SuppliersView { get; set; }
        public bool SuppliersCreate { get; set; }
        public bool SuppliersUpdate { get; set; }
        public bool SuppliersDelete { get; set; }
        public bool SuppliersReport { get; set; }
        public bool CustomersView { get; set; }
        public bool CustomersCreate { get; set; }
        public bool CustomersUpdate { get; set; }
        public bool CustomersDelete { get; set; }
        public bool CustomersReport { get; set; }
        public bool BuysView { get; set; }
        public bool BuysCreate { get; set; }
        public bool BuysUpdate { get; set; }
        public bool BuysDelete { get; set; }
        public bool BuysReport { get; set; }
        public bool SalesView { get; set; }
        public bool SalesCreate { get; set; }
        public bool SalesUpdate { get; set; }
        public bool SalesDelete { get; set; }
        public bool SalesReport { get; set; }
        public bool InventoryView { get; set; }
        public bool InventoryCreate { get; set; }
        public bool InventoryUpdate { get; set; }
        public bool InventoryDelete { get; set; }
        public bool InventoryReport { get; set; }
        public bool KardexView { get; set; }
        public bool KardexReport { get; set; }
        public bool BalanceSuppliersView { get; set; }
        public bool BalanceSuppliersCreate { get; set; }
        public bool BalanceSuppliersUpdate { get; set; }
        public bool BalanceSuppliersDelete { get; set; }
        public bool BalanceSuppliersReport { get; set; }
        public bool BalanceCustomersView { get; set; }
        public bool BalanceCustomersCreate { get; set; }
        public bool BalanceCustomersUpdate { get; set; }
        public bool BalanceCustomersDelete { get; set; }
        public bool BalanceCustomersReport { get; set; }
        public bool CashRegisterOpen { get; set; }
        public bool CashRegisterClose { get; set; }
        public DateTime CreationAt { get; set; }
        public DateTime ModificationAt { get; set; }
        public EUsers oUser { get; set; }
        public EUsers oUserCreator { get; set; }
        public EUsers oUserModification { get; set; }
    }
}

