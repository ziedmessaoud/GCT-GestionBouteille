import '../../domain/entities/terminal.dart';

class TerminalDto {
  final String  id;
  final String  name;
  final String? location;
  final String  status;       // "active" | "inactive" | "maintenance"
  final int     totalEvents;
  final String? lastActivityAt;
  final String? ipAddress;
  final String? version;

  const TerminalDto({
    required this.id,
    required this.name,
    required this.status,
    required this.totalEvents,
    this.location,
    this.lastActivityAt,
    this.ipAddress,
    this.version,
  });

  factory TerminalDto.fromJson(Map<String, dynamic> j) => TerminalDto(
    id:             j['id']?.toString() ?? '',
    name:           j['name']        as String?  ?? '—',
    location:       j['location']    as String?,
    status:         (j['status']     as String?) ?? 'inactive',
    totalEvents:    (j['totalEvents'] as num?)?.toInt() ?? 0,
    lastActivityAt: j['lastActivityAt'] as String?,
    ipAddress:      j['ipAddress']   as String?,
    version:        j['version']     as String?,
  );

  Terminal toDomain() => Terminal(
    id:             id,
    name:           name,
    location:       location,
    status:         _parseStatus(status),
    totalEvents:    totalEvents,
    lastActivityAt: lastActivityAt != null
        ? DateTime.tryParse(lastActivityAt!)?.toLocal()
        : null,
    ipAddress:      ipAddress,
    version:        version,
  );

  static TerminalStatus _parseStatus(String s) => switch (s.toLowerCase()) {
    'active'      => TerminalStatus.active,
    'maintenance' => TerminalStatus.maintenance,
    _             => TerminalStatus.inactive,
  };
}
