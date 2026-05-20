import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../../../../shared/presentation/atoms/app_text.dart';
import '../../../../shared/presentation/atoms/app_divider.dart';
import '../../../../core/constants/app_colors.dart';
import '../../../../core/constants/app_spacing.dart';
import '../../domain/entities/bottle.dart';

class BottleDetailCard extends StatelessWidget {
  final Bottle bottle;

  const BottleDetailCard({super.key, required this.bottle});

  @override
  Widget build(BuildContext context) {
    final fmt = DateFormat('dd/MM/yyyy');

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        // Header
        Container(
          width: double.infinity,
          padding: const EdgeInsets.all(AppSpacing.lg),
          decoration: BoxDecoration(
            gradient: LinearGradient(
              colors: [AppColors.of(context).primary, AppColors.of(context).secondary],
              begin: Alignment.topLeft,
              end: Alignment.bottomRight,
            ),
            borderRadius: BorderRadius.circular(AppSpacing.radiusLg),
          ),
          child: Column(
            children: [
              const Icon(Icons.propane_tank, color: Colors.white, size: 52),
              const SizedBox(height: AppSpacing.sm),
              AppText(
                'UID: ${bottle.uidHex}',
                variant: TextVariant.title,
                color:   Colors.white,
              ),
              AppText(bottle.typeName, variant: TextVariant.caption, color: Colors.white70),
            ],
          ),
        ),
        const SizedBox(height: AppSpacing.lg),

        // Details section
        _Section(title: 'Identification', rows: [
          _Row('Type',         bottle.typeName),
          _Row('Fabricant',    bottle.manufacturer ?? '-'),
          if (bottle.manufacturingDate != null)
            _Row('Date fabrication', fmt.format(bottle.manufacturingDate!)),
        ]),
        const AppDivider(),

        _Section(title: 'Poids & Pression', rows: [
          _Row('Poids vide',   bottle.weight != null ? '${bottle.weight} kg' : '-'),
          _Row('Pression min', bottle.minPressure != null ? '${bottle.minPressure} bar' : '-'),
          _Row('Pression max', bottle.maxPressure != null ? '${bottle.maxPressure} bar' : '-'),
        ]),
        const AppDivider(),

        _Section(title: 'Dernier remplissage', rows: [
          _Row('Remplisseur', bottle.lastFiller   ?? '-'),
          _Row('Site',        bottle.lastFillerSite ?? '-'),
          if (bottle.lastFillingDate != null)
            _Row('Date', fmt.format(bottle.lastFillingDate!)),
        ]),
        const AppDivider(),

        _Section(title: 'Échéances', rows: [
          if (bottle.nextMaintenanceDate != null)
            _Row('Prochaine maintenance', fmt.format(bottle.nextMaintenanceDate!),
                warning: bottle.nextMaintenanceDate!.isBefore(DateTime.now())),
          if (bottle.nextRejectingDate != null)
            _Row('Date de rejet', fmt.format(bottle.nextRejectingDate!),
                warning: bottle.nextRejectingDate!.isBefore(DateTime.now())),
        ]),
      ],
    );
  }
}

class _Section extends StatelessWidget {
  final String       title;
  final List<Widget> rows;
  const _Section({required this.title, required this.rows});

  @override
  Widget build(BuildContext context) {
    if (rows.isEmpty) return const SizedBox.shrink();
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: AppSpacing.sm),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          AppText(title, variant: TextVariant.label, color: AppColors.of(context).primary),
          const SizedBox(height: AppSpacing.sm),
          ...rows,
        ],
      ),
    );
  }
}

class _Row extends StatelessWidget {
  final String label;
  final String value;
  final bool   warning;
  const _Row(this.label, this.value, {this.warning = false});

  @override
  Widget build(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 4),
      child: Row(
        children: [
          Expanded(child: AppText(label, variant: TextVariant.caption)),
          AppText(
            value,
            variant: TextVariant.label,
            color: warning ? AppColors.of(context).error : null,
          ),
        ],
      ),
    );
  }
}
