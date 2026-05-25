# SOLID Example in C#

## Реализованные принципы SOLID

### S — Single Responsibility Principle
Каждый класс отвечает только за одну задачу.

### O — Open/Closed Principle
Можно добавлять новые способы отправки сообщений без изменения существующего кода.

### L — Liskov Substitution Principle
Любой IMessageSender можно подставить вместо другого.

### I — Interface Segregation Principle
Интерфейс IMessageSender содержит только необходимые методы.

### D — Dependency Inversion Principle
NotificationManager зависит от абстракции IMessageSender, а не от конкретных классов.