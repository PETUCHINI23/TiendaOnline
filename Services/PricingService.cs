namespace TiendaOnlineAPI.Services;
public interface IPricingService { decimal Calculate(decimal subtotal); }
public class StandardPricingService:IPricingService { public decimal Calculate(decimal subtotal)=>Math.Round(subtotal,2); }
public class DiscountPricingService:IPricingService { public decimal Calculate(decimal subtotal)=>Math.Round(subtotal*0.90m,2); }
