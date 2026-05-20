import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../data/datasources/statistics_remote_datasource.dart';
import '../../data/repositories/statistics_repository_impl.dart';
import '../../domain/entities/stats.dart';
import '../../domain/repositories/i_statistics_repository.dart';

final statisticsRemoteProvider =
    Provider<StatisticsRemoteDatasource>((ref) => StatisticsRemoteDatasource());

final statisticsRepositoryProvider = Provider<IStatisticsRepository>((ref) =>
    StatisticsRepositoryImpl(ref.read(statisticsRemoteProvider)));

final statsSummaryProvider = FutureProvider.autoDispose<StatsSummary>((ref) async {
  final repo   = ref.read(statisticsRepositoryProvider);
  final result = await repo.getSummary();
  return result.fold((f) => throw Exception(f.message), (s) => s);
});

final statsByOperationProvider =
    FutureProvider.autoDispose<List<StatsByOperation>>((ref) async {
  final repo   = ref.read(statisticsRepositoryProvider);
  final from   = DateTime.now().subtract(const Duration(days: 30));
  final result = await repo.getByOperation(from: from, to: DateTime.now());
  return result.fold((f) => throw Exception(f.message), (s) => s);
});
