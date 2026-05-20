import 'package:flutter/material.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../shared/presentation/molecules/stat_card.dart';
import '../../domain/entities/dashboard_summary.dart';

class KpiRow extends StatelessWidget {
  final DashboardSummary summary;

  const KpiRow({super.key, required this.summary});

  @override
  Widget build(BuildContext context) {
    final c = AppColors.of(context);
    final width = MediaQuery.of(context).size.width;
    final crossAxisCount = width >= 900 ? 4 : 2;
    final childAspectRatio = width >= 900 ? 1.6 : 1.4;

    return GridView.count(
      crossAxisCount:   crossAxisCount,
      crossAxisSpacing: 12,
      mainAxisSpacing:  12,
      childAspectRatio: childAspectRatio,
      shrinkWrap:       true,
      physics:          const NeverScrollableScrollPhysics(),
      children: [
        StatCard(
          title:     'Bouteilles',
          value:     summary.totalBottles.toString(),
          icon:      Icons.propane_tank_outlined,
          iconColor: c.primary,
          subtitle:  'Total enregistrées',
        ),
        StatCard(
          title:     "Aujourd'hui",
          value:     summary.eventsToday.toString(),
          icon:      Icons.bolt_outlined,
          iconColor: c.warning,
          subtitle:  'Événements',
        ),
        StatCard(
          title:     'Ce mois',
          value:     summary.eventsThisMonth.toString(),
          icon:      Icons.calendar_month_outlined,
          iconColor: c.purple,
          subtitle:  'Événements',
        ),
        StatCard(
          title:     'Terminaux',
          value:     summary.totalTerminals.toString(),
          icon:      Icons.terminal_outlined,
          iconColor: c.secondary,
          subtitle:  'Actifs',
        ),
      ],
    );
  }
}
