class BottleEvent {
  final String   id;
  final int      uid;
  final int      command;
  final String   operation;
  final String?  site;
  final String?  manufacturer;
  final double?  weight;
  final String?  controlResult;
  final DateTime currentDate;
  final DateTime? previousDate;
  final DateTime? nextDate;

  const BottleEvent({
    required this.id,
    required this.uid,
    required this.command,
    required this.operation,
    this.site,
    this.manufacturer,
    this.weight,
    this.controlResult,
    required this.currentDate,
    this.previousDate,
    this.nextDate,
  });

  String get uidHex => uid.toRadixString(16).toUpperCase().padLeft(8, '0');
}
