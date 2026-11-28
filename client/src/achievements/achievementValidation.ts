import type { AchievementSaveRequest } from '../types/Achievement'

export function validateAchievement(values: AchievementSaveRequest) {
  const errors: Partial<Record<'name' | 'description' | 'type' | 'requirementValue' | 'points', string>> = {}
  if (!values.name.trim()) errors.name = 'Name is required.'
  else if (values.name.length > 100) errors.name = 'Name cannot be longer than 100 characters.'
  if (!values.description.trim()) errors.description = 'Description is required.'
  else if (values.description.length > 300) errors.description = 'Description cannot be longer than 300 characters.'
  if (!values.type) errors.type = 'Achievement type is required.'
  const maximum = values.type === 'ScorePercentage' ? 100 : 1000
  if (!Number.isInteger(values.requirementValue) || values.requirementValue < 1 || values.requirementValue > maximum) {
    errors.requirementValue = `Requirement must be between 1 and ${maximum}.`
  }
  if (![5, 10, 15, 20].includes(values.points)) errors.points = 'AP must be 5, 10, 15 or 20.'
  return errors
}
