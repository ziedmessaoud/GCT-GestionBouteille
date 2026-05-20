import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../entities/stats.dart';

abstract class IStatisticsRepository {
  Future<Either<Failure, StatsSummary>> getSummary();
  Future<Either<Failure, List<StatsByOperation>>> getByOperation({
    DateTime? from, DateTime? to,
  });
  Future<Either<Failure, List<StatsByPeriod>>> getByPeriod({
    DateTime? from, DateTime? to, String groupBy,
  });
}
