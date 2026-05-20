import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../entities/dashboard_summary.dart';

abstract class IDashboardRepository {
  Future<Either<Failure, DashboardSummary>> getSummary();
}
