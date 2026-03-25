# ScreenCensor

ScreenCensor is a WinUI 3 desktop application that performs real-time screen analysis and overlays dynamic censor boxes on detected objects.

The goal of this project is to build a fast, modular pipeline for screen capture, object detection, and on-screen redaction. It is designed to support both pretrained and custom ONNX models, allowing flexible detection of sensitive content.

---

## Features

- Real-time screen capture (in progress)
- Object detection pipeline using ONNX (planned)
- Dynamic overlay system for censoring detected regions
- Modular architecture (capture → detection → overlay)
- Support for custom models and label filtering

---

## Current Status

The project is in early development.

What currently works:
- Application lifecycle (start / stop)
- Overlay window system
- Rendering of dynamic censor boxes (using test data)
- Core architecture and service pipeline

In progress:
- Screen capture integration
- ONNX model loading and inference
- Real-time detection loop

---

## Architecture

The project is split into clear components:

- **Capture** → handles screen or window capture
- **Detection** → runs object detection (ONNX)
- **Overlay** → renders censor boxes on screen
- **Services** → coordinates the pipeline
- **Core** → shared interfaces and models

This separation makes it easier to swap models, change capture sources, or extend functionality later.

---

## Tech Stack

- C#
- WinUI 3
- Windows App SDK
- (Planned) ONNX Runtime

---

## Goals

- Build a performant real-time detection pipeline
- Support custom-trained models
- Allow filtering by labels (e.g., person, text, specific objects)
- Keep the system modular and easy to extend

---

## Future Improvements

- GPU acceleration for inference
- Adjustable confidence thresholds
- UI for selecting models and capture targets
- Multi-monitor support
- Blur / pixelation effects (instead of solid boxes)

---

## Why I Built This

I wanted to build something that combines real-time systems, computer vision, and desktop UI in a practical way. This project is also a step toward learning how production-style pipelines are structured.

---

## Getting Started

Clone the repo and open the solution in Visual Studio.
