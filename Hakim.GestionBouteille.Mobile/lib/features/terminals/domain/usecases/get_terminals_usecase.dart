import 'package:dartz/dartz.dart';
import '../../../../core/errors/failure.dart';
import '../entities/terminal.dart';
import '../repositories/i_terminals_repository.dart';

class GetTerminalsUseCase {
  final ITerminalsRepository _repo;
  const GetTerminalsUseCase(this._repo);

  Future<Either<Failure, List<Terminal>>> call() => _repo.getTerminals();
}
