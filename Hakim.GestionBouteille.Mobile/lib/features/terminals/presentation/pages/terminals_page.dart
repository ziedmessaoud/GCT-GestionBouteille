import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../../../presentation/widgets/organisms/bottom_nav_bar.dart';
import '../organisms/terminal_card.dart';
import '../providers/terminals_provider.dart';

// ── Page ──────────────────────────────────────────────────────────────────────

class TerminalsPage extends ConsumerStatefulWidget {
  final int               navIndex;
  final ValueChanged<int> onNavChanged;

  const TerminalsPage({
    super.key,
    required this.navIndex,
    required this.onNavChanged,
  });

  @override
  ConsumerState<TerminalsPage> createState() => _TerminalsPageState();
}

class _TerminalsPageState extends ConsumerState<TerminalsPage> {
  late final TextEditingController _searchCtrl;

  @override
  void initState() {
    super.initState();
    _searchCtrl = TextEditingController();
  }

  @override
  void dispose() {
    _searchCtrl.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final c     = AppColors.of(context);
    final state = ref.watch(terminalsProvider);

    return Scaffold(
      backgroundColor: Theme.of(context).scaffoldBackgroundColor,
      appBar: _TerminalsAppBar(
        totalCount: state.totalCount,
        onRefresh: () {
          _searchCtrl.clear();
          ref.read(terminalsProvider.notifier)
            ..search('')
            ..load();
        },
      ),
      bottomNavigationBar: BottomNavBar(
        currentIndex: widget.navIndex,
        onTap:        widget.onNavChanged,
      ),
      body: Column(
        children: [
          // ── Search bar ──────────────────────────────────────────────────
          _SearchBar(
            controller: _searchCtrl,
            onChanged:  (v) => ref.read(terminalsProvider.notifier).search(v),
            onClear:    () {
              _searchCtrl.clear();
              ref.read(terminalsProvider.notifier).search('');
            },
          ),

          // ── Filter chips ────────────────────────────────────────────────
          _FilterRow(
            current:   state.filter,
            onSelect:  (f) =>
                ref.read(terminalsProvider.notifier).setFilter(f),
          ),

          // ── List ────────────────────────────────────────────────────────
          Expanded(
            child: _buildBody(context, c, state),
          ),
        ],
      ),
    );
  }

  Widget _buildBody(BuildContext context, AppColors c, TerminalsState state) {
    if (state.isLoading) {
      return const _LoadingList();
    }

    if (state.hasError) {
      return _ErrorState(
        message:  state.errorMessage ?? 'Erreur inconnue',
        onRetry:  () => ref.read(terminalsProvider.notifier).load(),
      );
    }

    if (state.displayed.isEmpty) {
      return _EmptyState(
        isFiltered: state.query.isNotEmpty ||
            state.filter != TerminalFilter.all,
      );
    }

    return RefreshIndicator(
      color:     c.primary,
      onRefresh: () => ref.read(terminalsProvider.notifier).load(),
      child: ListView.separated(
        padding: const EdgeInsets.fromLTRB(
            AppSpacing.md, AppSpacing.sm, AppSpacing.md, 80),
        itemCount:  state.displayed.length,
        separatorBuilder: (_, __) =>
            const SizedBox(height: AppSpacing.sm),
        itemBuilder: (_, i) => TerminalCard(
          terminal: state.displayed[i],
          onTap:    () {
            // Placeholder: navigate to terminal detail when route exists
            ScaffoldMessenger.of(context).showSnackBar(
              SnackBar(
                content: Text(state.displayed[i].name),
                duration: const Duration(seconds: 1),
              ),
            );
          },
        ),
      ),
    );
  }
}

// ── AppBar ────────────────────────────────────────────────────────────────────

class _TerminalsAppBar extends StatelessWidget implements PreferredSizeWidget {
  final int        totalCount;
  final VoidCallback onRefresh;

  const _TerminalsAppBar({
    required this.totalCount,
    required this.onRefresh,
  });

  @override
  Size get preferredSize => const Size.fromHeight(kToolbarHeight);

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return AppBar(
      backgroundColor:        Theme.of(context).scaffoldBackgroundColor,
      elevation:              0,
      scrolledUnderElevation: 0,
      automaticallyImplyLeading: false,
      title: Row(
        children: [
          Text(
            'Terminaux',
            style: TextStyle(
              fontSize:   18,
              fontWeight: FontWeight.w600,
              color:      c.textPrimary,
            ),
          ),
          if (totalCount > 0) ...[
            const SizedBox(width: AppSpacing.sm),
            Container(
              padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
              decoration: BoxDecoration(
                color:        c.primary.withOpacity(0.12),
                borderRadius: BorderRadius.circular(20),
              ),
              child: Text(
                '$totalCount',
                style: TextStyle(
                  fontSize:   11,
                  fontWeight: FontWeight.w700,
                  color:      c.badgeBlueText,
                ),
              ),
            ),
          ],
        ],
      ),
      actions: [
        IconButton(
          icon:      Icon(Icons.refresh_outlined, color: c.textSecondary),
          tooltip:   'Actualiser',
          onPressed: onRefresh,
        ),
      ],
      bottom: PreferredSize(
        preferredSize: const Size.fromHeight(0.5),
        child: Container(height: 0.5, color: c.border),
      ),
    );
  }
}

// ── Search bar ────────────────────────────────────────────────────────────────

class _SearchBar extends StatelessWidget {
  final TextEditingController controller;
  final ValueChanged<String>  onChanged;
  final VoidCallback          onClear;

  const _SearchBar({
    required this.controller,
    required this.onChanged,
    required this.onClear,
  });

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Padding(
      padding: const EdgeInsets.fromLTRB(
          AppSpacing.md, AppSpacing.md, AppSpacing.md, AppSpacing.sm),
      child: Container(
        height: 42,
        decoration: BoxDecoration(
          color:        Theme.of(context).colorScheme.surface,
          borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
          border:       Border.all(color: c.border, width: 0.5),
        ),
        child: Row(
          children: [
            const SizedBox(width: AppSpacing.sm),
            Icon(Icons.search, size: 18, color: c.textSecondary),
            const SizedBox(width: AppSpacing.sm),
            Expanded(
              child: TextField(
                controller:   controller,
                onChanged:    onChanged,
                style: TextStyle(
                    fontSize: 13,
                    color:    c.textPrimary),
                decoration: InputDecoration(
                  hintText:        'Rechercher un terminal...',
                  hintStyle:       TextStyle(fontSize: 13, color: c.textSecondary),
                  border:          InputBorder.none,
                  isDense:         true,
                  contentPadding:  EdgeInsets.zero,
                ),
              ),
            ),
            // Clear button
            ValueListenableBuilder<TextEditingValue>(
              valueListenable: controller,
              builder: (_, value, __) => value.text.isEmpty
                  ? const SizedBox.shrink()
                  : GestureDetector(
                      onTap: onClear,
                      child: Padding(
                        padding: const EdgeInsets.symmetric(
                            horizontal: AppSpacing.sm),
                        child: Icon(Icons.close,
                            size: 16, color: c.textSecondary),
                      ),
                    ),
            ),
          ],
        ),
      ),
    );
  }
}

// ── Filter chips row ──────────────────────────────────────────────────────────

class _FilterRow extends StatelessWidget {
  final TerminalFilter           current;
  final ValueChanged<TerminalFilter> onSelect;

  const _FilterRow({required this.current, required this.onSelect});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return SizedBox(
      height: 40,
      child: ListView(
        scrollDirection: Axis.horizontal,
        padding: const EdgeInsets.symmetric(
            horizontal: AppSpacing.md),
        children: TerminalFilter.values.map((f) {
          final active = current == f;
          return Padding(
            padding: const EdgeInsets.only(right: AppSpacing.sm),
            child: GestureDetector(
              onTap: () => onSelect(f),
              child: AnimatedContainer(
                duration: const Duration(milliseconds: 200),
                curve:    Curves.easeInOut,
                padding: const EdgeInsets.symmetric(
                    horizontal: 14, vertical: 0),
                decoration: BoxDecoration(
                  color: active
                      ? c.primary
                      : Theme.of(context).colorScheme.surface,
                  borderRadius: BorderRadius.circular(20),
                  border: Border.all(
                    color: active ? c.primary : c.border,
                    width: 0.8,
                  ),
                ),
                child: Center(
                  child: AnimatedDefaultTextStyle(
                    duration: const Duration(milliseconds: 200),
                    style: TextStyle(
                      fontSize:   12,
                      fontWeight: active
                          ? FontWeight.w600
                          : FontWeight.w400,
                      color: active
                          ? Colors.white
                          : c.textSecondary,
                    ),
                    child: Text(f.label),
                  ),
                ),
              ),
            ),
          );
        }).toList(),
      ),
    );
  }
}

// ── Empty state ───────────────────────────────────────────────────────────────

class _EmptyState extends StatelessWidget {
  final bool isFiltered;
  const _EmptyState({required this.isFiltered});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Center(
      child: Column(
        mainAxisSize: MainAxisSize.min,
        children: [
          Icon(Icons.router_outlined, size: 48, color: c.textSecondary),
          const SizedBox(height: AppSpacing.md),
          Text(
            isFiltered
                ? 'Aucun terminal trouvé'
                : 'Aucun terminal disponible',
            style: TextStyle(
              fontSize:   15,
              fontWeight: FontWeight.w500,
              color:      c.textPrimary,
            ),
          ),
          if (isFiltered) ...[
            const SizedBox(height: AppSpacing.sm),
            Text(
              'Modifiez vos critères de recherche',
              style: TextStyle(fontSize: 12, color: c.textSecondary),
            ),
          ],
        ],
      ),
    );
  }
}

// ── Error state ───────────────────────────────────────────────────────────────

class _ErrorState extends StatelessWidget {
  final String       message;
  final VoidCallback onRetry;
  const _ErrorState({required this.message, required this.onRetry});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return Center(
      child: Padding(
        padding: const EdgeInsets.all(AppSpacing.xl),
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.cloud_off_outlined, size: 48, color: c.textSecondary),
            const SizedBox(height: AppSpacing.md),
            Text(
              'Erreur de chargement',
              style: TextStyle(
                fontSize:   16,
                fontWeight: FontWeight.w600,
                color:      c.textPrimary,
              ),
            ),
            const SizedBox(height: AppSpacing.sm),
            Text(
              message,
              textAlign: TextAlign.center,
              style: TextStyle(fontSize: 13, color: c.textSecondary),
            ),
            const SizedBox(height: AppSpacing.lg),
            TextButton.icon(
              onPressed: onRetry,
              icon:  const Icon(Icons.refresh),
              label: const Text('Réessayer'),
              style: TextButton.styleFrom(
                foregroundColor: c.primary,
              ),
            ),
          ],
        ),
      ),
    );
  }
}

// ── Loading shimmer ───────────────────────────────────────────────────────────

class _LoadingList extends StatelessWidget {
  const _LoadingList();

  @override
  Widget build(BuildContext context) {
    return ListView.separated(
      padding: const EdgeInsets.fromLTRB(
          AppSpacing.md, AppSpacing.sm, AppSpacing.md, 80),
      itemCount:  6,
      separatorBuilder: (_, __) => const SizedBox(height: AppSpacing.sm),
      itemBuilder: (_, __) => const _ShimmerCard(),
    );
  }
}

class _ShimmerCard extends StatefulWidget {
  const _ShimmerCard();

  @override
  State<_ShimmerCard> createState() => _ShimmerCardState();
}

class _ShimmerCardState extends State<_ShimmerCard>
    with SingleTickerProviderStateMixin {
  late final AnimationController _ctrl;
  late final Animation<double>   _anim;

  @override
  void initState() {
    super.initState();
    _ctrl = AnimationController(
      vsync:    this,
      duration: const Duration(milliseconds: 1200),
    )..repeat();
    _anim = Tween<double>(begin: -2.0, end: 2.0).animate(
      CurvedAnimation(parent: _ctrl, curve: Curves.easeInOut),
    );
  }

  @override
  void dispose() {
    _ctrl.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    return AnimatedBuilder(
      animation: _anim,
      builder: (_, __) {
        final gradient = LinearGradient(
          begin: Alignment(_anim.value - 1, 0),
          end:   Alignment(_anim.value + 1, 0),
          colors: [c.surfaceElevated, c.border, c.surfaceElevated],
          stops: const [0.0, 0.5, 1.0],
        );
        return Container(
          height: 78,
          decoration: BoxDecoration(
            borderRadius: BorderRadius.circular(AppSpacing.radiusMd),
            gradient:     gradient,
          ),
        );
      },
    );
  }
}
