using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Google.Crypto.Tink.Signature;

namespace AplicativoDeTarefas.Lazy
{
    public class LazyView : ContentView
    {
        
        public static readonly BindableProperty TipoDaViewCustomizadaProperty = BindableProperty.Create(nameof(TipoViewCustomizada), typeof(Type), typeof(LazyView));
        public Type TipoViewCustomizada
        {
            get => (Type)GetValue(TipoDaViewCustomizadaProperty);
            set => SetValue(TipoDaViewCustomizadaProperty, value);
        }

        public bool IsLoaded { get; set; }

        public async Task LoadViewAsync()
        {
            await Task.Delay(450);
            if (IsLoaded || TipoViewCustomizada == null)
                return;

            // Instanciar a view declarada e definir a mesma BindingContext
            if(Activator.CreateInstance(TipoViewCustomizada) is View view)
            {
                view.BindingContext = this.BindingContext;
                Content = view;
                IsLoaded = true;
            }

            await Task.CompletedTask;
        }
    }
}
