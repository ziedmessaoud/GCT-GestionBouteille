enum TerminalStatus { active, inactive, maintenance }

extension TerminalStatusX on TerminalStatus {
  String get label => switch (this) {
    TerminalStatus.active      => 'Actif',
    TerminalStatus.inactive    => 'Inactif',
    TerminalStatus.maintenance => 'Maintenance',
  };
}

class Terminal {
  final String         id;
  final String         name;
  final String?        location;
  final TerminalStatus status;
  final int            totalEvents;
  final DateTime?      lastActivityAt;
  final String?        ipAddress;
  final String?        version;

  const Terminal({
    required this.id,
    required this.name,
    required this.status,
    required this.totalEvents,
    this.location,
    this.lastActivityAt,
    this.ipAddress,
    this.version,
  });
}
