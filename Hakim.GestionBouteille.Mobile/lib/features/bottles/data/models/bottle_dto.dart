import '../../../../core/utils/operation_helper.dart';
import '../../domain/entities/bottle.dart';

class BottleDto {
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

  const BottleDto({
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

  factory BottleDto.fromJson(Map<String, dynamic> json) => BottleDto(
    id:                  json['id']               as String,
    uid:                 (json['uid']             as num).toInt(),
    type:                (json['type']            as num).toInt(),
    typeName:            json['typeName']         as String? ?? '',
    weight:              (json['weight']          as num?)?.toDouble(),
    minPressure:         (json['minPressure']     as num?)?.toDouble(),
    maxPressure:         (json['maxPressure']     as num?)?.toDouble(),
    manufacturer:        json['manufacturer']     as String?,
    manufacturingDate:   json['manufacturingDate'] != null
        ? DateTime.tryParse(json['manufacturingDate'] as String) : null,
    lastFiller:          json['lastFiller']       as String?,
    lastFillerSite:      json['lastFillerSite']   as String?,
    lastFillingDate:     json['lastFillingDate']  != null
        ? DateTime.tryParse(json['lastFillingDate'] as String) : null,
    nextMaintenanceDate: json['nextMaintenanceDate'] != null
        ? DateTime.tryParse(json['nextMaintenanceDate'] as String) : null,
    nextRejectingDate:   json['nextRejectingDate'] != null
        ? DateTime.tryParse(json['nextRejectingDate'] as String) : null,
  );

  Bottle toDomain() => Bottle(
    id:                  id,
    uid:                 uid,
    type:                type,
    typeName:            typeName,
    weight:              weight,
    minPressure:         minPressure,
    maxPressure:         maxPressure,
    manufacturer:        manufacturer,
    manufacturingDate:   manufacturingDate,
    lastFiller:          lastFiller,
    lastFillerSite:      lastFillerSite,
    lastFillingDate:     lastFillingDate,
    nextMaintenanceDate: nextMaintenanceDate,
    nextRejectingDate:   nextRejectingDate,
  );
}

class BottleEventDto {
  final String   id;
  final int      uid;
  final int      command;
  final String?  site;
  final String?  manufacturer;
  final double?  weight;
  final String?  controlResult;
  final DateTime currentDate;
  final DateTime? previousDate;
  final DateTime? nextDate;

  const BottleEventDto({
    required this.id,
    required this.uid,
    required this.command,
    this.site,
    this.manufacturer,
    this.weight,
    this.controlResult,
    required this.currentDate,
    this.previousDate,
    this.nextDate,
  });

  factory BottleEventDto.fromJson(Map<String, dynamic> json) => BottleEventDto(
    id:            json['id']            as String,
    uid:           (json['uid']          as num).toInt(),
    command:       (json['command']      as num).toInt(),
    site:          json['site']          as String?,
    manufacturer:  json['manufacturer']  as String?,
    weight:        (json['weight']       as num?)?.toDouble(),
    controlResult: json['controlResult'] as String?,
    currentDate:   DateTime.parse(json['currentDate'] as String),
    previousDate:  json['previousDate']  != null
        ? DateTime.tryParse(json['previousDate'] as String) : null,
    nextDate:      json['nextDate']      != null
        ? DateTime.tryParse(json['nextDate'] as String) : null,
  );

  BottleEvent toDomain() => BottleEvent(
    id:            id,
    uid:           uid,
    command:       command,
    operation:     OperationHelper.commandToName(command),
    site:          site,
    manufacturer:  manufacturer,
    weight:        weight,
    controlResult: controlResult,
    currentDate:   currentDate,
    previousDate:  previousDate,
    nextDate:      nextDate,
  );
}
