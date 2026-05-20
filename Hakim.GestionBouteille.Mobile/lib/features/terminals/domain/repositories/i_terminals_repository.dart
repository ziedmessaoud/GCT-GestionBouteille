import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../entities/terminal.dart';

abstract class ITerminalsRepository {
  Future<Either<Failure, List<Terminal>>> getTerminals();
}
