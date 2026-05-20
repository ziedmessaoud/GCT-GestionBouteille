import '../../../../core/utils/operation_helper.dart';
import '../../domain/entities/dashboard_summary.dart';

class DashboardSummaryDto {
  final int               totalBottles;
  final int               eventsToday;
  final int               eventsThisMonth;
  final int               totalTerminals;
  final DateTime?         lastEventAt;
  final List<Map<String, dynamic>> todayByOperation;
  final List<Map<String, dynamic>> recentEvents;

  const DashboardSummaryDto({
    required this.totalBottles,
    required this.eventsToday,
    required this.eventsThisMonth,
    required this.totalTerminals,
    this.lastEventAt,
    required this.todayByOperation,
    required this.recentEvents,
  });

  factory DashboardSummaryDto.fromJson(Map<String, dynamic> json) {
    final d = json['data'] as Map<String, dynamic>? ?? json;
    return DashboardSummaryDto(
      totalBottles:    d['totalBottles']    as int,
      eventsToday:     d['eventsToday']     as int,
      eventsThisMonth: d['eventsThisMonth'] as int,
      totalTerminals:  d['totalTerminals']  as int,
      lastEventAt: d['lastEventAt'] != null
          ? DateTime.tryParse(d['lastEventAt'] as String)
          : null,
      todayByOperation: (d['todayByOperation'] as List? ?? [])
          .cast<Map<String, dynamic>>(),
      recentEvents: (d['recentEvents'] as List? ?? [])
          .cast<Map<String, dynamic>>(),
    );
  }

  DashboardSummary toDomain() {
    return DashboardSummary(
      totalBottles:    totalBottles,
      eventsToday:     eventsToday,
      eventsThisMonth: eventsThisMonth,
      totalTerminals:  totalTerminals,
      lastEventAt:     lastEventAt,
      todayByOperation: todayByOperation.map((e) {
        final cmd = e['command'] as int;
        return OperationCount(
          command:   cmd,
          operation: OperationHelper.commandToName(cmd),
          count:     e['count'] as int,
        );
      }).toList(),
      recentEvents: recentEvents.map((e) {
        final cmd = e['command'] as int;
        return RecentEvent(
          id:            e['id']            as String,
          uid:           (e['uid'] as num).toInt(),
          command:       cmd,
          operation:     OperationHelper.commandToName(cmd),
          site:          e['site']          as String?,
          manufacturer:  e['manufacturer']  as String?,
          weight:        (e['weight'] as num?)?.toDouble(),
          controlResult: e['controlResult'] as String?,
          currentDate:   DateTime.parse(e['currentDate'] as String),
        );
      }).toList(),
    );
  }
}
