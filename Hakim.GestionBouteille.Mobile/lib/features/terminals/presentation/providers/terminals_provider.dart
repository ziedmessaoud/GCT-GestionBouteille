import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../data/datasources/terminals_remote_datasource.dart';
import '../../data/repositories/terminals_repository_impl.dart';
import '../../domain/entities/terminal.dart';
import '../../domain/repositories/i_terminals_repository.dart';
import '../../domain/usecases/get_terminals_usecase.dart';

// ── Dependency providers ───────────────────────────────────────────────────────

final _terminalsRemoteProvider =
    Provider<TerminalsRemoteDatasource>((_) => TerminalsRemoteDatasource());

final _terminalsRepoProvider = Provider<ITerminalsRepository>((ref) =>
    TerminalsRepositoryImpl(ref.read(_terminalsRemoteProvider)));

final _getTerminalsUseCaseProvider = Provider<GetTerminalsUseCase>(
    (ref) => GetTerminalsUseCase(ref.read(_terminalsRepoProvider)));

// ── Filter enum ────────────────────────────────────────────────────────────────

enum TerminalFilter { all, active, inactive, maintenance }

extension TerminalFilterX on TerminalFilter {
  String get label => switch (this) {
    TerminalFilter.all         => 'Tous',
    TerminalFilter.active      => 'Actifs',
    TerminalFilter.inactive    => 'Inactifs',
    TerminalFilter.maintenance => 'En maintenance',
  };
}

// ── State ──────────────────────────────────────────────────────────────────────

class TerminalsState {
  final List<Terminal>   allTerminals;
  final List<Terminal>   displayed;
  final TerminalFilter   filter;
  final String           query;
  final bool             isLoading;
  final bool             hasError;
  final String?          errorMessage;

  const TerminalsState({
    this.allTerminals = const [],
    this.displayed    = const [],
    this.filter       = TerminalFilter.all,
    this.query        = '',
    this.isLoading    = false,
    this.hasError     = false,
    this.errorMessage,
  });

  int get totalCount => allTerminals.length;

  TerminalsState copyWith({
    List<Terminal>?  allTerminals,
    List<Terminal>?  displayed,
    TerminalFilter?  filter,
    String?          query,
    bool?            isLoading,
    bool?            hasError,
    String?          errorMessage,
  }) =>
      TerminalsState(
        allTerminals:  allTerminals  ?? this.allTerminals,
        displayed:     displayed     ?? this.displayed,
        filter:        filter        ?? this.filter,
        query:         query         ?? this.query,
        isLoading:     isLoading     ?? this.isLoading,
        hasError:      hasError      ?? this.hasError,
        errorMessage:  errorMessage  ?? this.errorMessage,
      );
}

// ── Notifier ───────────────────────────────────────────────────────────────────

class TerminalsNotifier extends StateNotifier<TerminalsState> {
  final GetTerminalsUseCase _useCase;

  TerminalsNotifier(this._useCase) : super(const TerminalsState()) {
    load();
  }

  Future<void> load() async {
    state = state.copyWith(isLoading: true, hasError: false, errorMessage: null);
    final result = await _useCase();
    result.fold(
      (f) => state = state.copyWith(
        isLoading:    false,
        hasError:     true,
        errorMessage: f.message,
      ),
      (list) {
        final sorted = _sorted(list);
        state = state.copyWith(
          isLoading:    false,
          allTerminals: sorted,
          displayed:    _applyFilters(sorted, state.query, state.filter),
        );
      },
    );
  }

  void search(String q) {
    state = state.copyWith(
      query:     q,
      displayed: _applyFilters(state.allTerminals, q, state.filter),
    );
  }

  void setFilter(TerminalFilter f) {
    state = state.copyWith(
      filter:    f,
      displayed: _applyFilters(state.allTerminals, state.query, f),
    );
  }

  // ── Helpers ─────────────────────────────────────────────────────────────────

  /// Active terminals first, then maintenance, then inactive.
  static List<Terminal> _sorted(List<Terminal> src) {
    const order = {
      TerminalStatus.active:      0,
      TerminalStatus.maintenance: 1,
      TerminalStatus.inactive:    2,
    };
    return [...src]..sort((a, b) =>
        (order[a.status] ?? 3).compareTo(order[b.status] ?? 3));
  }

  static List<Terminal> _applyFilters(
    List<Terminal>  src,
    String          q,
    TerminalFilter  f,
  ) {
    var result = src;

    // Text search
    if (q.trim().isNotEmpty) {
      final lower = q.toLowerCase();
      result = result.where((t) =>
        t.name.toLowerCase().contains(lower) ||
        t.id.toLowerCase().contains(lower)   ||
        (t.location?.toLowerCase().contains(lower) ?? false)
      ).toList();
    }

    // Status filter
    return switch (f) {
      TerminalFilter.all         => result,
      TerminalFilter.active      =>
          result.where((t) => t.status == TerminalStatus.active).toList(),
      TerminalFilter.inactive    =>
          result.where((t) => t.status == TerminalStatus.inactive).toList(),
      TerminalFilter.maintenance =>
          result.where((t) => t.status == TerminalStatus.maintenance).toList(),
    };
  }
}

// ── Provider ───────────────────────────────────────────────────────────────────

final terminalsProvider =
    StateNotifierProvider<TerminalsNotifier, TerminalsState>((ref) =>
        TerminalsNotifier(ref.read(_getTerminalsUseCaseProvider)));
