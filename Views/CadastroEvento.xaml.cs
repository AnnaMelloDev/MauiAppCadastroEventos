using System;
using Microsoft.Maui.Controls;
using MauiAppCadastroEventos.Models;

namespace MauiAppCadastroEventos.Views;

public partial class CadastroEvento : ContentPage
{
    public CadastroEvento()
    {
        InitializeComponent();
    }

    // Corrigido: adicionado o '?' em object? sender
    private async void Button_Clicked(object? sender, EventArgs e)
    {
        try 
        {
            var ev = new Evento
            {
                Nome = ent_nome.Text ?? "Sem Nome",
                Local = ent_local.Text ?? "Sem Local",
                DataInicio = dtp_inicio.Date.GetValueOrDefault(),
                DataTermino = dtp_termino.Date.GetValueOrDefault(),
                NumeroParticipantes = (int)stp_participantes.Value,
                CustoPorParticipante = string.IsNullOrWhiteSpace(ent_custo.Text) ? 0 : decimal.Parse(ent_custo.Text)
            };

            if (ev.DataTermino < ev.DataInicio)
            {
                await this.DisplayAlertAsync("Aviso", "A data de término não pode ser anterior à data de início.", "OK");
                return;
            }

            await Navigation.PushAsync(new ResumoEvento()
            {
                BindingContext = ev
            });
        } 
        catch (Exception) 
        {
            await this.DisplayAlertAsync("Erro", "Preencha todos os campos corretamente.", "OK");
        }
    }
}