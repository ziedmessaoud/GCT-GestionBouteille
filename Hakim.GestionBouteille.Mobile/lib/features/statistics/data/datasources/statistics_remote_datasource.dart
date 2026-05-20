import 'package:dio/dio.dart';
import 'package:intl/intl.dart';
import '../../../../core/errors/app_exception.dart';
import '../../../../core/network/api_client.dart';
import '../../../../core/network/endpoints.dart';
import '../../../../core/utils/operation_helper.dart';
import '../../domain/entities/stats.dart';

class StatisticsRemoteDatasource {
  final Dio _dio;
  final _fmt = DateFormat("yyyy-MM-dd");

  StatisticsRemoteDatasource({Dio? dio}) : _dio = dio ?? ApiClient.instance;

  Future<StatsSummary> getSummary() async {
    try {
      final res = await _dio.get(Endpoints.statsSummary);
      final d   = res.data['data'] as Map<String, dynamic>;
      return StatsSummary(
        totalEvents:  d['totalEvents']  as int? ?? 0,
        totalBottles: d['totalBottles'] as int? ?? 0,
        byOperation:  _mapByOp(d['byOperation'] as List? ?? []),
        byPeriod:     _mapByPeriod(d['byPeriod']    as List? ?? []),
      );
    } on DioException catch (e) {
      throw ServerException(
          e.response?.data?['message'] as String? ?? 'Erreur serveur');
    }
  }

  Future<List<StatsByOperation>> getByOperation({
    DateTime? from, DateTime? to,
  }) async {
    try {
      final res = await _dio.get(Endpoints.statsByOperation, queryParameters: {
        if (from != null) 'from': _fmt.format(from),
        if (to   != null) 'to':   _fmt.format(to),
      });
      final data = res.data['data'];
      final raw  = data is List
          ? data
          : (data as Map<String, dynamic>?)?['operations'] as List? ?? [];
      return raw.cast<Map<String, dynamic>>().map((e) {
        final cmd = e['command'] as int;
        return StatsByOperation(
          command:   cmd,
          operation: OperationHelper.commandToName(cmd),
          count:     e['currentCount'] as int? ?? e['count'] as int? ?? 0,
        );
      }).toList();
    } on DioException catch (e) {
      throw ServerException(
          e.response?.data?['message'] as String? ?? 'Erreur serveur');
    }
  }

  Future<List<StatsByPeriod>> getByPeriod({
    DateTime? from, DateTime? to, String groupBy = 'day',
  }) async {
    try {
      final res = await _dio.get(Endpoints.statsByPeriod, queryParameters: {
        'groupBy':           groupBy,
        if (from != null) 'from': _fmt.format(from),
        if (to   != null) 'to':   _fmt.format(to),
      });
      return _mapByPeriod(res.data['data'] as List? ?? []);
    } on DioException catch (e) {
      throw ServerException(
          e.response?.data?['message'] as String? ?? 'Erreur serveur');
    }
  }

  List<StatsByOperation> _mapByOp(List raw) => raw
      .cast<Map<String, dynamic>>()
      .map((e) {
        final cmd = e['command'] as int;
        return StatsByOperation(
          command:   cmd,
          operation: OperationHelper.commandToName(cmd),
          count:     e['count'] as int,
        );
      })
      .toList();

  List<StatsByPeriod> _mapByPeriod(List raw) => raw
      .cast<Map<String, dynamic>>()
      .map((e) => StatsByPeriod(
            period: e['period'] as String,
            count:  e['count']  as int,
          ))
      .toList();
}
