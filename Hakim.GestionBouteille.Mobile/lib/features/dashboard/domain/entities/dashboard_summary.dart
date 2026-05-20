class OperationCount {
  final int    command;
  final String operation;
  final int    count;
  const OperationCount({required this.command, required this.operation, required this.count});
}

class RecentEvent {
  final String  id;
  final int     uid;
  final int     command;
  final String  operation;
  final String? site;
  final String? manufacturer;
  final double? weight;
  final String? controlResult;
  final DateTime currentDate;

  const RecentEvent({
    required this.id,
    required this.uid,
    required this.command,
    required this.operation,
    this.site,
    this.manufacturer,
    this.weight,
    this.controlResult,
    required this.currentDate,
  });
}

class DashboardSummary {
  final int               totalBottles;
  final int               eventsToday;
  final int               eventsThisMonth;
  final int               totalTerminals;
  final DateTime?         lastEventAt;
  final List<OperationCount> todayByOperation;
  final List<RecentEvent>    recentEvents;

  const DashboardSummary({
    required this.totalBottles,
    required this.eventsToday,
    required this.eventsThisMonth,
    required this.totalTerminals,
    this.lastEventAt,
    required this.todayByOperation,
    required this.recentEvents,
  });
}
