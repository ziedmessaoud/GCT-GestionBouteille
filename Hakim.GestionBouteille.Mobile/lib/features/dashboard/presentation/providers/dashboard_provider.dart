import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../data/datasources/dashboard_remote_datasource.dart';
import '../../data/repositories/dashboard_repository_impl.dart';
import '../../domain/entities/dashboard_summary.dart';
import '../../domain/repositories/i_dashboard_repository.dart';
import '../../domain/usecases/get_summary_usecase.dart';

final dashboardRemoteProvider =
    Provider<DashboardRemoteDatasource>((ref) => DashboardRemoteDatasource());

final dashboardRepositoryProvider = Provider<IDashboardRepository>((ref) =>
    DashboardRepositoryImpl(ref.read(dashboardRemoteProvider)));

final getSummaryUseCaseProvider = Provider<GetSummaryUseCase>(
    (ref) => GetSummaryUseCase(ref.read(dashboardRepositoryProvider)));

final dashboardProvider = FutureProvider.autoDispose<DashboardSummary>((ref) async {
  final usecase = ref.read(getSummaryUseCaseProvider);
  final result  = await usecase();
  return result.fold(
    (failure) => throw Exception(failure.message),
    (summary) => summary,
  );
});
