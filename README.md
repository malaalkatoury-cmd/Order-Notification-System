# Order Notification System
A simple C# Console Application that simulates an order processing system using asynchronous-style notifications through events and delegates.

## Technical Implementation Details:

- **Delegate:** Defined `OrderHandler` to encapsulate methods that handle order notifications.
- **Event:** Used `OrderPlaced` event inside `OrderService` to notify all subscribers when a valid order is created.
- **Lambda Expression:** - Used in `Program.cs` for a quick logging subscription.
  - Used to define the filtering logic within the `Func` property.
- **Extension Method:** Created `FormatOrderMessage` in the `StringExtensions` static class to extend the `string` type for custom formatting.
- **Func/Predicate:** Implemented a `Func<string, bool>` named `filter` to validate the order name before processing it.

## How to Run:
1. Clone the repository.
2. Open the solution in Visual Studio or VS Code.
3. Run the project.
4. Enter an order name (more than 3 characters) to see the notifications in action.
