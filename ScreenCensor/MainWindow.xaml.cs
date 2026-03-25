using Microsoft.UI.Xaml;
using ScreenCensor.Capture;
using ScreenCensor.Core;
using ScreenCensor.Detection;
using ScreenCensor.Overlay;
using ScreenCensor.Services;
using System;
using System.Collections.Generic;

namespace ScreenCensor
{
    public sealed partial class MainWindow : Window
    {
        private AppCoordinator? _coordinator;

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void StartButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "Starting...";

                DetectorModelPackage modelPackage = new();

                IFrameSource frameSource = new CaptureService();
                IObjectDetector objectDetector = new OnnxObjectDetector(modelPackage);
                IOverlayService overlayService = new OverlayService();

                _coordinator = new AppCoordinator(
                    frameSource,
                    objectDetector,
                    overlayService);

                await _coordinator.StartAsync();

                await overlayService.ShowDetectionsAsync(new List<DetectionResult>
                {
                    new DetectionResult
                    {
                        Label = "person",
                        Confidence = 0.95f,
                        X = 100,
                        Y = 100,
                        Width = 200,
                        Height = 300
                    },
                    new DetectionResult
                    {
                        Label = "cat",
                        Confidence = 0.88f,
                        X = 400,
                        Y = 220,
                        Width = 160,
                        Height = 140
                    }
                });

                StartButton.IsEnabled = false;
                StopButton.IsEnabled = true;
                StatusText.Text = "Running";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Start failed: {ex.Message}";
            }
        }

        private async void StopButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusText.Text = "Stopping...";

                if (_coordinator is not null)
                {
                    await _coordinator.StopAsync();
                    _coordinator = null;
                }

                StartButton.IsEnabled = true;
                StopButton.IsEnabled = false;
                StatusText.Text = "Stopped";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"Stop failed: {ex.Message}";
            }
        }
    }
}