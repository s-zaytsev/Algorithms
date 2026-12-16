namespace Algorithms;

public class Cashier
{
    private readonly int _customerNumberForDiscount;
    private readonly int _discountPercent;
    private readonly IDictionary<int, int> _products;
    private int _currentCustomer;

    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        _customerNumberForDiscount = n;
        _discountPercent = discount;
        _currentCustomer = 1;
        _products = new Dictionary<int, int>();

        for (int i = 0; i < products.Length; i++)
        {
            _products.Add(products[i], prices[i]);
        }
    }

    public double GetBill(int[] product, int[] amount)
    {
        var price = 0d;

        for (int i = 0; i < product.Length; i++)
        {
            price += _products[product[i]] * amount[i];
        }

        if (_currentCustomer == _customerNumberForDiscount && _discountPercent > 0)
        {
            price *= ((100 - _discountPercent) / (double)100);
            _currentCustomer = 0;
        }

        _currentCustomer++;
        return price;
    }
}