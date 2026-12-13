using System.Globalization;

namespace ArtGallery.Models;

// Форматування ціни: 1 250 000 грн (групування розрядів пробілом)
public static class Money
{
    private static readonly NumberFormatInfo Nfi = new() { NumberGroupSeparator = " ", NumberDecimalSeparator = "," };

    public static string Uah(this decimal value) =>
        value.ToString(value % 1 == 0 ? "#,0" : "#,0.00", Nfi) + " грн";
}
