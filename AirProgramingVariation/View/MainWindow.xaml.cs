using AirProgramingVariation.@abstract;
using AirProgramingVariation.Characters;
using AirProgramingVariation.Interface;
using AirProgramingVariation.Method;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AirProgramingVariation
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        SheepLady? _sheepLady { get; set; } = null;

        private void StackPanel_Loaded(object sender, RoutedEventArgs e)
        {
            var sheepFactory = new SheepFactory();
            var sheep = sheepFactory.CreateInstance();
           var newLady =  sheep.ToSheepLadyMixer();

            _sheepLady = newLady;
        }




        /// <summary>
        /// 呼び出し側
        /// ///Dependency Injection 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

         readonly IInjectionSperm? _injectionSperm;

        private void SpermEjaculationButton_Click(object sender, RoutedEventArgs e)
        {
            

            var ひつじ人間 = new Character();

            var callEjaculate = new CallEjaculation(_injectionSperm!);
            callEjaculate.Ejaculate(ひつじ人間);
        }




    }
}
