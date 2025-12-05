using System;
using System.Collections.Generic;
using Nop.Core.Domain.Catalog;
using Microsoft.AspNetCore.Http;


namespace Nop.Services.Catalog
{
    /// <summary>
    /// Compare products service
    /// </summary>
    public partial class CompareProductsService : ICompareProductsService
    {
        #region Constants

        /// <summary>
        /// Compare products cookie name
        /// </summary>
        private const string COMPARE_PRODUCTS_COOKIE_NAME = "nop.CompareProducts";

        #endregion

        #region Fields

        private readonly HttpContext _httpContext;
        private readonly IProductService _productService;
        private readonly CatalogSettings _catalogSettings;

        #endregion

        #region Ctor

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="httpContext">HTTP context</param>
        /// <param name="productService">Product service</param>
        /// <param name="catalogSettings">Catalog settings</param>
        public CompareProductsService(HttpContext httpContext, IProductService productService,
            CatalogSettings catalogSettings)
        {
            this._httpContext = httpContext;
            this._productService = productService;
            this._catalogSettings = catalogSettings;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Gets a "compare products" identifier list
        /// </summary>
        /// <returns>"compare products" identifier list</returns>
        protected virtual List<int> GetComparedProductIds()
        {
            var productIds = new List<int>();
            var compareCookieValue = _httpContext.Request.Cookies[COMPARE_PRODUCTS_COOKIE_NAME];
            if (string.IsNullOrEmpty(compareCookieValue))
                return productIds;
            string[] values = compareCookieValue.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (values == null)
                return productIds;
            foreach (string productId in values)
            {
                if (int.TryParse(productId, out int prodId) && !productIds.Contains(prodId))
                    productIds.Add(prodId);
            }

            return productIds;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Clears a "compare products" list
        /// </summary>
        public virtual void ClearCompareProducts()
        {
            if (_httpContext.Request.Cookies.ContainsKey(COMPARE_PRODUCTS_COOKIE_NAME))
            {
                _httpContext.Response.Cookies.Delete(COMPARE_PRODUCTS_COOKIE_NAME);
            }
        }

        /// <summary>
        /// Gets a "compare products" list
        /// </summary>
        /// <returns>"Compare products" list</returns>
        public virtual IList<Product> GetComparedProducts()
        {
            var products = new List<Product>();
            var productIds = GetComparedProductIds();
            foreach (int productId in productIds)
            {
                var product = _productService.GetProductById(productId);
                if (product != null && product.Published && !product.Deleted)
                    products.Add(product);
            }
            return products;
        }

        /// <summary>
        /// Removes a product from a "compare products" list
        /// </summary>
        /// <param name="productId">Product identifier</param>
        public virtual void RemoveProductFromCompareList(int productId)
        {
            var oldProductIds = GetComparedProductIds();
            var newProductIds = new List<int>();
            newProductIds.AddRange(oldProductIds);
            newProductIds.Remove(productId);

            if (!_httpContext.Request.Cookies.ContainsKey(COMPARE_PRODUCTS_COOKIE_NAME))
                return;

            var cookieValue = string.Join(",", newProductIds);
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(10.0),
                HttpOnly = true
            };
            _httpContext.Response.Cookies.Append(COMPARE_PRODUCTS_COOKIE_NAME, cookieValue, cookieOptions);
        }

        /// <summary>
        /// Adds a product to a "compare products" list
        /// </summary>
        /// <param name="productId">Product identifier</param>
        public virtual void AddProductToCompareList(int productId)
        {
            var oldProductIds = GetComparedProductIds();
            var newProductIds = new List<int>();
            newProductIds.Add(productId);
            foreach (int oldProductId in oldProductIds)
                if (oldProductId != productId)
                    newProductIds.Add(oldProductId);

            var productIdsToStore = new List<int>();
            int i = 1;
            foreach (int newProductId in newProductIds)
            {
                productIdsToStore.Add(newProductId);
                if (i == _catalogSettings.CompareProductsNumber)
                    break;
                i++;
            }

            var cookieValue = string.Join(",", productIdsToStore);
            var cookieOptions = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(10.0),
                HttpOnly = true
            };
            _httpContext.Response.Cookies.Append(COMPARE_PRODUCTS_COOKIE_NAME, cookieValue, cookieOptions);
        }

        #endregion
    }
}
