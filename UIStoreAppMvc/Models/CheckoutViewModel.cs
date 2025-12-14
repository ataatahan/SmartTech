using Application.DTOs.CartItemDTOs;

using System.Collections.Generic;



namespace UIStoreAppMvc.Models

{

    public class CheckoutViewModel

    {

        public IEnumerable<CartItemDto> Items { get; set; } = new List<CartItemDto>();

        public decimal SubTotal { get; set; }

        public decimal Discount { get; set; }

        public decimal Shipping { get; set; }

        public decimal Total { get; set; }

        public bool IsCorporate { get; set; }

        public bool IsAgency { get; set; }



        // Yeni: Teslimat adresi alanları

        public string AddressLine { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string District { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string Country { get; set; } = "Türkiye";

    }

}