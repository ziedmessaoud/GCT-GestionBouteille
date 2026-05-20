import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import '../../../../shared/presentation/atoms/app_loader.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../shared/presentation/molecules/app_search_bar.dart';
import '../../../../shared/presentation/molecules/empty_state.dart';
import '../../../../shared/presentation/templates/main_template.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../organisms/bottle_list_item.dart';
import '../providers/bottles_provider.dart';

class BottlesPage extends ConsumerWidget {
  final int            navIndex;
  final ValueChanged<int> onNavChanged;

  const BottlesPage({
    super.key,
    required this.navIndex,
    required this.onNavChanged,
  });

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final state = ref.watch(bottlesProvider);

    return MainTemplate(
      title:           'Bouteilles',
      currentNavIndex: navIndex,
      onNavChanged:    onNavChanged,
      body: Column(
        children: [
          // Search bar
          Padding(
            padding: const EdgeInsets.all(AppSpacing.md),
            child: AppSearchBar(
              hint:      'Rechercher par UID...',
              onChanged: (v) => ref.read(bottlesProvider.notifier).setFilter(v),
            ),
          ),

          // Count badge
          if (state.totalCount > 0)
            Padding(
              padding: const EdgeInsets.symmetric(horizontal: AppSpacing.md),
              child: Row(
                children: [
                  AppText(
                    '${state.totalCount} bouteille(s)',
                    variant: TextVariant.caption,
                    color:   AppColors.of(context).textSecondary,
                  ),
                ],
              ),
            ),
          const SizedBox(height: AppSpacing.sm),

          // List
          Expanded(
            child: state.hasError && state.items.isEmpty
                ? EmptyState(
                    icon:        Icons.error_outline,
                    title:       'Erreur de chargement',
                    subtitle:    state.errorMessage,
                    actionLabel: 'Réessayer',
                    onAction:    () => ref.read(bottlesProvider.notifier).load(refresh: true),
                  )
                : state.items.isEmpty && !state.isLoadingMore
                    ? const EmptyState(
                        icon:     Icons.propane_tank_outlined,
                        title:    'Aucune bouteille',
                        subtitle: 'Modifiez vos filtres de recherche',
                      )
                    : NotificationListener<ScrollNotification>(
                        onNotification: (notif) {
                          if (notif.metrics.pixels >=
                                  notif.metrics.maxScrollExtent - 200 &&
                              state.hasNextPage &&
                              !state.isLoadingMore) {
                            ref.read(bottlesProvider.notifier).load();
                          }
                          return false;
                        },
                        child: RefreshIndicator(
                          onRefresh: () =>
                              ref.read(bottlesProvider.notifier).load(refresh: true),
                          child: ListView.builder(
                            padding: const EdgeInsets.symmetric(
                                horizontal: AppSpacing.md),
                            itemCount:
                                state.items.length + (state.isLoadingMore ? 1 : 0),
                            itemBuilder: (ctx, i) {
                              if (i == state.items.length) {
                                return const Center(
                                  child: Padding(
                                    padding: EdgeInsets.all(AppSpacing.md),
                                    child: AppLoader(size: 24),
                                  ),
                                );
                              }
                              final bottle = state.items[i];
                              return BottleListItem(
                                bottle: bottle,
                                onTap:  () => context.push(
                                    '/bottles/${bottle.uid}',
                                    extra: bottle),
                              );
                            },
                          ),
                        ),
                      ),
          ),
        ],
      ),
    );
  }
}
