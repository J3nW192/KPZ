namespace FlashlightBuilder;

public sealed class PocketFlashlightBuilder() : ConfiguredFlashlightBuilder(
    "Кишеньковий", "Компактний корпус з ABS-пластику", "Світлодіод, 120 лм", "2 батарейки AAA", "Торцева кнопка");

public sealed class HikingFlashlightBuilder() : ConfiguredFlashlightBuilder(
    "Туристичний", "Герметичний алюмінієвий корпус", "Світлодіод, 450 лм", "Акумулятор 18650, USB-C", "Кнопка з трьома режимами");

public sealed class WorkshopFlashlightBuilder() : ConfiguredFlashlightBuilder(
    "Майстерневий", "Прогумований корпус із магнітом", "Панель COB, 750 лм", "Акумулятор 21700, USB-C", "Бічний перемикач");
