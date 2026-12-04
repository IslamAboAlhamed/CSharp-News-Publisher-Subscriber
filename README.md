# 📰 News Publisher & Subscriber

A simple yet practical **C# Windows Forms application** demonstrating the **Publisher-Subscriber Design Pattern** using Events and Delegates.

This project demonstrates how multiple subscribers can listen for news updates from a single publisher through an event-driven communication system.
## 📸 Project Preview

<img width="1430" height="983" alt="image" src="https://github.com/user-attachments/assets/2a14d189-119f-40e0-ad92-f4f50780a69b" />

## ✨ Features

- 📝 **Publish News:** Create and publish news articles with a title and description.
- 📡 **Multiple Subscribers:** Support multiple subscribers receiving the same news updates.
- 🔔 **Event Notifications:** Automatically notify subscribers whenever new news is published.
- 🔗 **Subscribe:** Allow subscribers to register for news notifications.
- 🔕 **Unsubscribe:** Allow subscribers to stop receiving notifications.
- 🎨 **User-Friendly Interface:** A simple and clean Windows Forms interface.

## 🛠️ Technologies Used

- C#
- .NET Windows Forms
- Events & Delegates
- Object-Oriented Programming (OOP)
- Event-Driven Programming

## ⚙️ How It Works

The application follows the Publisher-Subscriber pattern:

1. The Publisher creates and publishes a news article.
2. Subscribers register for notifications using the `Subscribe` method.
3. When a new article is published, the Publisher raises an event.
4. All subscribed forms receive the notification.
5. Subscribers can unsubscribe at any time.

## 🎯 Learning Objectives

This project helped me practice and understand:

- C# Events and Delegates.
- The Publisher-Subscriber design pattern.
- Event-driven programming.
- Communication between Windows Forms.
- Handling multiple event subscribers.

## 🚀 Getting Started

1. Clone this repository.
2. Open the solution file (`.sln`) in Visual Studio.
