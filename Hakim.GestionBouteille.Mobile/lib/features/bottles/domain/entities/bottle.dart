class Bottle {
  final String  id;
  final int     uid;
  final int     type;
  final String  typeName;
  final double? weight;
  final double? minPressure;
  final double? maxPressure;
  final String? manufacturer;
  final DateTime? manufacturingDate;
  final String? lastFiller;
  final String? lastFillerSite;
  final DateTime? lastFillingDate;
  final DateTime? nextMaintenanceDate;
  final DateTime? nextRejectingDate;

  const Bottle({
    required this.id,
    required this.uid,
    required this.type,
    required this.typeName,
    this.weight,
    this.minPressure,
    this.maxPressure,
    this.manufacturer,
    this.manufacturingDate,
    this.lastFiller,
    this.lastFillerSite,
    this.lastFillingDate,
    this.nextMaintenanceDate,
    this.nextRejectingDate,
  });

  String get uidHex => uid.toRadixString(16).toUpperCase().padLeft(8, '0');
}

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
}
