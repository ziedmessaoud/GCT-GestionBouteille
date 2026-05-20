import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import '../../../../shared/presentation/atoms/app_loader.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../shared/presentation/molecules/empty_state.dart';
import '../../../../shared/presentation/molecules/stat_card.dart';
import '../../../../shared/presentation/templates/main_template.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../organisms/operation_chart.dart';
import '../providers/statistics_provider.dart';

class StatisticsPage extends ConsumerWidget {
  final int            navIndex;
  final ValueChanged<int> onNavChanged;

  const StatisticsPage({
    super.key,
    required this.navIndex,
    required this.onNavChanged,
  });

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final summaryAsync = ref.watch(statsSummaryProvider);
    final byOpAsync    = ref.watch(statsByOperationProvider);

    return MainTemplate(
      title:           'Statistiques',
      currentNavIndex: navIndex,
      onNavChanged:    onNavChanged,
      actions: [
        IconButton(
          icon:      const Icon(Icons.refresh_outlined),
          onPressed: () {
            ref.invalidate(statsSummaryProvider);
            ref.invalidate(statsByOperationProvider);
          },
        ),
      ],
      body: RefreshIndicator(
        onRefresh: () async {
          ref.invalidate(statsSummaryProvider);
          ref.invalidate(statsByOperationProvider);
        },
        child: ListView(
          padding: const EdgeInsets.all(AppSpacing.md),
          children: [
            // KPI cards
            summaryAsync.when(
              loading: () => const Center(child: AppLoader()),
              error:   (e, _) => EmptyState(
                icon:        Icons.error_outline,
                title:       'Erreur',
                subtitle:    e.toString().replaceAll('Exception: ', ''),
                actionLabel: 'Réessayer',
                onAction:    () => ref.invalidate(statsSummaryProvider),
              ),
              data: (s) => GridView.count(
                crossAxisCount:   2,
                crossAxisSpacing: 12,
                mainAxisSpacing:  12,
                childAspectRatio: 1.4,
                shrinkWrap:       true,
                physics:          const NeverScrollableScrollPhysics(),
                children: [
                  StatCard(
                    title:     'Événements totaux',
                    value:     s.totalEvents.toString(),
                    icon:      Icons.bolt_outlined,
                    iconColor: AppColors.of(context).warning,
                  ),
                  StatCard(
                    title:     'Bouteilles',
                    value:     s.totalBottles.toString(),
                    icon:      Icons.propane_tank_outlined,
                    iconColor: AppColors.of(context).primary,
                  ),
                ],
              ),
            ),

            const SizedBox(height: AppSpacing.lg),

            // Bar chart — by operation
            const AppText('Répartition par opération', variant: TextVariant.title),
            const SizedBox(height: AppSpacing.sm),
            byOpAsync.when(
              loading: () => const Center(child: AppLoader()),
              error:   (e, _) => EmptyState(
                icon:     Icons.bar_chart_outlined,
                title:    'Données indisponibles',
                subtitle: e.toString().replaceAll('Exception: ', ''),
              ),
              data: (list) => list.isEmpty
                  ? const EmptyState(
                      icon:  Icons.bar_chart_outlined,
                      title: 'Aucune donnée',
                    )
                  : OperationChart(data: list),
            ),

            const SizedBox(height: AppSpacing.lg),

            // Legend
            byOpAsync.maybeWhen(
              data: (list) => Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const AppText('Détail', variant: TextVariant.title),
                  const SizedBox(height: AppSpacing.sm),
                  ...list.map((op) => Padding(
                    padding: const EdgeInsets.symmetric(vertical: 4),
                    child: Row(
                      children: [
                        Expanded(
                          child: AppText(op.operation, variant: TextVariant.body),
                        ),
                        Container(
                          padding: const EdgeInsets.symmetric(
                              horizontal: 10, vertical: 3),
                          decoration: BoxDecoration(
                            color: AppColors.of(context).primary.withOpacity(0.1),
                            borderRadius: BorderRadius.circular(12),
                          ),
                          child: AppText(
                            op.count.toString(),
                            variant: TextVariant.label,
                            color:   AppColors.of(context).primary,
                          ),
                        ),
                      ],
                    ),
                  )),
                ],
              ),
              orElse: () => const SizedBox.shrink(),
            ),
          ],
        ),
      ),
    );
  }
}
