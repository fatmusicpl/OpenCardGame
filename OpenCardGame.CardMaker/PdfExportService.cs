using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using OpenCardGame.CardMaker.Views;
using OpenCardGame.Core;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace OpenCardGame.CardMaker.Services;

public class PdfExportService
{
    public async Task ExportCardsToPdfAsync(string filePath, IEnumerable<Card> cards)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var cardImages = new List<byte[]>();

        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            // Ukryte okno o docelowym rozmiarze wydruku 300 DPI
            var tempWindow = new Window
            {
                Width = 744,
                Height = 1038,
                ShowInTaskbar = false,
                Background = Avalonia.Media.Brushes.White,
                Position = new PixelPoint(-3000, -3000) // Schowane poza ekranem
            };
            tempWindow.Show();

            foreach (var card in cards)
            {
                var view = new PrintCardView { DataContext = card };

                // Wymuś ponowne powiadomienie o zmianie dla ikony podtypu,
                // aby konwerter zdążył załadować bitmapę przed zrzutem.
                var iconName = card.CardTypeIconName;
                card.CardTypeIconName = "None";
                card.CardTypeIconName = iconName;

                var viewbox = new Viewbox
                {
                    Child = view,
                    Stretch = Stretch.Fill
                };

                tempWindow.Content = viewbox;

                tempWindow.Measure(new Avalonia.Size(744, 1038));
                tempWindow.Arrange(new Rect(0, 0, 744, 1038));
                tempWindow.UpdateLayout();
                Dispatcher.UIThread.RunJobs(); // przetwarza kolejkę UI (ładowanie obrazów)
                await Task.Delay(100);
                Dispatcher.UIThread.RunJobs();

                var renderTarget = new RenderTargetBitmap(new PixelSize(744, 1038), new Vector(96, 96));
                renderTarget.Render(tempWindow);

                using var ms = new MemoryStream();
                renderTarget.Save(ms);
                cardImages.Add(ms.ToArray());

                renderTarget.Dispose();
            }

            tempWindow.Close();
        });

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                page.PageColor(QuestPDF.Helpers.Colors.White);

                page.Content().Grid(grid =>
                {
                    grid.Columns(2);
                    grid.Spacing(15);

                    foreach (var img in cardImages)
                    {
                        // Wymiary idealnie dopasowane pod karty MTG
                        grid.Item()
                            .Width(2.48f, QuestPDF.Infrastructure.Unit.Inch)
                            .Height(3.46f, QuestPDF.Infrastructure.Unit.Inch)
                            .Image(img)
                            .FitArea();
                    }
                });
            });
        }).GeneratePdf(filePath);
    }
}