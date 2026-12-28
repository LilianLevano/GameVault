using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using GameVault.App.Controls;

namespace GameVault.App.ViewModels
{
    /// <summary>
    /// Shared by all ViewModels: loading state, message for the MEssageBanner and handling of API errors
    /// </summary>
    public abstract partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool isBusy;
        [ObservableProperty]
        private string? message;
        [ObservableProperty]
        private MessageKind messageKind;

        protected void ShowMessage(MessageKind kind, string text)
        {
            MessageKind = kind;
            Message = text;
        }

        /// <summary>
        /// Runs an action that calls the API, with the loading indicator, and turns exceptions into a message.
        /// </summary>
        protected async Task RunAsync(Func<Task> action)
        {
            if (IsBusy)
            {
                return;
            }

            IsBusy = true;
            Message = null;

            try
            {
                await action();
            }
            catch (HttpRequestException ex) when (ex.StatusCode is null)
            {
                ShowMessage(MessageKind.Error, "De server is niet bereikbaar. Probeer het later opnieuw.");
            }
            catch (HttpRequestException)
            {
                ShowMessage(MessageKind.Error, "Er ging iets mis op de server.");
            }
            catch (TaskCanceledException)
            {
                ShowMessage(MessageKind.Error, "De server antwoordt niet op tijd.");
            }
            catch (JsonException)
            {
                ShowMessage(MessageKind.Error, "Onverwacht antwoord van de server.");
            }
            catch (Exception)
            {
                ShowMessage(MessageKind.Error, "Er is iets misgegaan.");
            }
            finally
            {
                IsBusy = false;
            }

        }
    }
}
