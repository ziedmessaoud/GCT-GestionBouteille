class StatsByOperation {
  final int    command;
  final String operation;
  final int    count;
  const StatsByOperation({
    required this.command,
    required this.operation,
    required this.count,
  });
}

class StatsByPeriod {
  final String period;
  final int    count;
  const StatsByPeriod({required this.period, required this.count});
}

class StatsSummary {
  final int                    totalEvents;
  final int                    totalBottles;
  final List<StatsByOperation> byOperation;
  final List<StatsByPeriod>    byPeriod;

  const StatsSummary({
    required this.totalEvents,
    required this.totalBottles,
    required this.byOperation,
    required this.byPeriod,
  });
}
