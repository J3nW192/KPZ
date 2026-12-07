namespace FlashlightBuilder;

public interface IPrototype<out T>
{
    T Clone();
}
