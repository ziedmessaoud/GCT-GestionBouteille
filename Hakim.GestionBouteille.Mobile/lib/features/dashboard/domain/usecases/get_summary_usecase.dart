import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../entities/dashboard_summary.dart';
import '../repositories/i_dashboard_repository.dart';

class GetSummaryUseCase {
  final IDashboardRepository _repo;
  const GetSummaryUseCase(this._repo);

  Future<Either<Failure, DashboardSummary>> call() => _repo.getSummary();
}
