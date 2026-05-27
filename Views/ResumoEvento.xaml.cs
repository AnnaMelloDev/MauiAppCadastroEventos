using System;
using Microsoft.Maui.Controls;

namespace MauiAppCadastroEventos.Views;

public partial class ResumoEvento : ContentPage
{
    public ResumoEvento()
    {
        InitializeComponent();
    }

    // Corrigido: adicionado o '?' em object? sender
    private async void Button_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}