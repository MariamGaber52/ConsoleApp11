#region Q1 
/**In C#:the main difference between a class and a struct is reference vs. value semantics:
 * 
class==>(Reference type):**Assigned / passed by reference(shared state), heap - allocated, nullable by default, supports inheritance and polymorphism, and uses reference equality by default. Best for entities, services, and complex objects.

struct==> (Value type):**Copied by value(independent copy), typically stored inline (stack or embedded), non-nullable by default (`T?` for nullable), cannot inherit from other classes/structs (only interfaces), and risks **boxing** if cast to object/interfaces. Best for small, immutable data (ideally ≤ 16 bytes).**/

#endregion