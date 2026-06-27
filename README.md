# Accounting Software UI Automation Testing

A console application for automated testing of an accounting system, built with **C#** and **FlaUI**. The program connects to a database, iterates through accounts, performs UI interactions, captures screenshots, and validates results using an OCR microservice.

## Demo(click)

[![Demo](https://img.youtube.com/vi/tinQKgMBvdY/0.jpg)](https://youtu.be/tinQKgMBvdY)

## How It Works

The program connects to a database to retrieve a list of accounts. For each account, it logs into the accounting application, navigates to the target section, changes the date, and takes a screenshot of the resulting data. The screenshot is sent to a Python OCR microservice that extracts and returns the data as serialized output through the console. Once all accounts are processed, the user receives an output file containing the extracted data along with a boolean flag per account indicating whether the accounting software calculated the values correctly.

## Multithreading

To avoid blocking while waiting for the OCR microservice to respond, the program uses multithreading — the OCR processing runs in a separate thread, allowing the main flow to continue without unnecessary delays.

## Tech Stack

- **C#** — main application
- **FlaUI** — UI automation for desktop interaction
- **Python** — OCR microservice for image data extraction
- **Database** — stores account data used during testing
