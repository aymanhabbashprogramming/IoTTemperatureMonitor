# IoT Temperature Monitor

A temperature monitoring system that connects a simulated sensor to the cloud through Azure IoT Hub, shows the data live on a dashboard, and lets you control the sensor remotely.

## Overview
The project has two programs. The first one simulates a temperature sensor: it generates realistic readings and sends them to the cloud. The second one is a monitoring dashboard that receives these readings as they arrive and displays them. The dashboard can also send commands to the sensor, such as pausing it or changing how often it sends data.

The project was developed for the Cloud Computing course at Selçuk University.

## Screenshots

### Dashboard
![Dashboard](screenshots/dashboard.png)

### Sensor
![Sensor](screenshots/sensor.png)

## Architecture
The two programs never talk to each other directly; all communication goes through the cloud:
- **Sensor → IoT Hub:** sends a temperature reading in JSON format at a regular interval.
- **IoT Hub → Dashboard:** the dashboard reads new messages from the hub's built-in endpoint.
- **Dashboard → IoT Hub → Sensor:** the dashboard sends commands, and the sensor executes them and replies with the result.

## Features
- Simulated sensor with a repeating cycle: normal temperature, gradual rise, then gradual fall.
- Live chart showing the last 30 readings.
- Progress bar that changes color by temperature: green below 25, orange from 25 to 30, red above 30.
- Live statistics: minimum, maximum, average and number of messages received.
- Remote control of the sensor: pause, resume, change the send interval, and close both programs.
- Connection strings are kept in a separate file that is never uploaded to GitHub.

## Technologies
- C# and .NET Framework 4.8
- Windows Forms with the Chart control
- Azure IoT Hub (Free tier F1)
- Microsoft.Azure.Devices.Client – sending data from the sensor
- Azure.Messaging.EventHubs – reading data in the dashboard
- Microsoft.Azure.Devices – sending commands to the sensor
- MQTT protocol and JSON

## Project Structure
- **TemperatureSensor:** console app that simulates the sensor, sends readings and executes commands.
- **TemperatureDashboard:** WinForms app for the monitoring and control dashboard.
- **secrets.example.config (in each project):** template for the connection strings file.
