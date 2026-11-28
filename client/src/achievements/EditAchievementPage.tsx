
import { useEffect, useRef, useState, type FormEvent } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { Alert, Button, Card, Container, Form, Spinner } from 'react-bootstrap'
import { Link, useNavigate, useParams } from 'react-router-dom'
import AdminAchievementService from '../services/AdminAchievementService'
import type { AchievementSaveRequest } from '../types/Achievement'
import './AchievementFormPages.css'
import { validateAchievement } from './achievementValidation'
import usePageTitle from '../shared/usePageTitle'

const EditAchievementPage = () => {
  usePageTitle('Edit Achievement')
  const { id } = useParams()
  const achievementId = Number(id)
  const navigate = useNavigate()
  const queryClient = useQueryClient()

  const [error, setError] = useState<string | null>(null)
  const errorRef = useRef<HTMLDivElement>(null)
  const [attempted, setAttempted] = useState(false)
  const [invalidSubmitCount, setInvalidSubmitCount] = useState(0)
  useEffect(() => {
    if (invalidSubmitCount > 0) errorRef.current?.focus()
  }, [invalidSubmitCount])

  // Move focus to the error so screen reader users hear it, as with the other forms.
  useEffect(() => {
    if (error) errorRef.current?.focus()
  }, [error])
  const [form, setForm] = useState<AchievementSaveRequest | null>(null)

  const {
    data: achievement,
    isPending,
    isError,
  } = useQuery({
    queryKey: ['admin-achievement', achievementId],
    queryFn: () => AdminAchievementService.getById(achievementId),
    enabled: Number.isInteger(achievementId) && achievementId > 0,
  })

  const updateMutation = useMutation({
    mutationFn: (data: AchievementSaveRequest) =>
      AdminAchievementService.update(achievementId, data),

    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: ['admin-achievements'],
      })
      navigate('/admin/achievements', {
        state: { successMessage: 'Achievement updated successfully.' },
      })
    },

    onError: (error: Error) => {
      setError(error.message)
    },
  })

  if (!Number.isInteger(achievementId) || achievementId <= 0) {
    return (
      <Container className="mt-4">
        <Alert variant="danger">Invalid achievement ID.</Alert>
      </Container>
    )
  }

  if (isPending) {
    return (
      <Container className="text-center mt-5" role="status">
        <Spinner animation="border" />
        <p className="mt-2">Loading achievement...</p>
      </Container>
    )
  }

  if (isError || !achievement) {
    return (
      <Container className="mt-4">
        <Alert variant="danger">Could not load achievement.</Alert>
      </Container>
    )
  }

  if (achievement.isGoal) {
    return (
      <Container className="mt-4">
        <Alert variant="warning">
          System goals cannot be edited.
        </Alert>
        <Link to="/admin/achievements" className="btn btn-outline-primary">
          Back
        </Link>
      </Container>
    )
  }

  const values: AchievementSaveRequest = form ?? {
    name: achievement.name,
    description: achievement.description,
    type: achievement.type,
    requirementValue: achievement.requirementValue,
    points: achievement.points,
    isActive: achievement.isActive,
  }

  const errors = validateAchievement(values)
  const errorFor = (field: keyof typeof errors) => attempted ? errors[field] : undefined

  const handleSubmit = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()
    setError(null)
    setAttempted(true)
    if (Object.keys(errors).length > 0) {
      setInvalidSubmitCount((count) => count + 1)
      return
    }

    updateMutation.mutate(values)
  }

  return (
    <Container className="achievement-form-page management-page mt-4 mb-4">
      <div className="mb-4">
        <h1>Edit Achievement</h1>
        <p className="text-muted">
          Update the achievement details and requirements.
        </p>
      </div>

      <Card className="border-warning">
        <Card.Body>
          <Alert variant="warning">
            <strong>Before saving:</strong> Existing unlocks are kept, even if requirements change.
            Changing Achievement Points changes the AP awarded to users who already unlocked it
            and may affect Hall of Fame rankings. Active achievements are checked again for
            all users and may unlock for additional users. Publishing status is unchanged.
          </Alert>

          <Form noValidate onSubmit={handleSubmit}>
            {(error || (attempted && Object.keys(errors).length > 0)) && (
              <Alert ref={errorRef} tabIndex={-1} variant="danger" role="alert">
                <strong>Please correct the following errors:</strong>
                {attempted && (
                  <ul className="mb-0 mt-2">
                    {Object.entries(errors).map(([field, message]) => <li key={field}>{message}</li>)}
                  </ul>
                )}
                {error && <div>{error}</div>}
              </Alert>
            )}

            <Form.Group className="mb-3" controlId="achievementName">
              <Form.Label>Name</Form.Label>
              <Form.Control
                type="text"
                required
                maxLength={100}
                isInvalid={Boolean(errorFor('name'))}
                aria-invalid={Boolean(errorFor('name'))}
                aria-describedby={errorFor('name') ? 'achievement-name-error' : undefined}
                value={values.name}
                onChange={(event) =>
                  setForm({ ...values, name: event.target.value })
                }
              />
              {errorFor('name') && (
                <Form.Control.Feedback id="achievement-name-error" type="invalid">
                  {errorFor('name')}
                </Form.Control.Feedback>
              )}
            </Form.Group>

            <Form.Group className="mb-3" controlId="achievementDescription">
              <Form.Label>Description</Form.Label>
              <Form.Control
                as="textarea"
                rows={3}
                required
                maxLength={300}
                isInvalid={Boolean(errorFor('description'))}
                aria-invalid={Boolean(errorFor('description'))}
                aria-describedby={errorFor('description') ? 'achievement-description-error' : undefined}
                value={values.description}
                onChange={(event) =>
                  setForm({ ...values, description: event.target.value })
                }
              />
              {errorFor('description') && (
                <Form.Control.Feedback id="achievement-description-error" type="invalid">
                  {errorFor('description')}
                </Form.Control.Feedback>
              )}
            </Form.Group>

            <Form.Group className="mb-3" controlId="achievementType">
              <Form.Label>Requirement Type</Form.Label>
              <Form.Select
                required
                isInvalid={Boolean(errorFor('type'))}
                aria-invalid={Boolean(errorFor('type'))}
                aria-describedby={errorFor('type') ? 'achievement-type-error' : undefined}
                value={values.type}
                onChange={(event) =>
                  setForm({ ...values, type: event.target.value })
                }
              >
                <option value="ChallengesCompleted">Challenges Completed</option>
                <option value="ScorePercentage">Score Percentage</option>
                <option value="SecondAttemptImprovement">
                  Second Attempt Improvement
                </option>
                <option value="SameChallengeAttempts">
                  Same Challenge Attempts
                </option>
                <option value="ChallengesCreated">Challenges Created</option>
                <option value="CreatorUniqueParticipants">
                  Creator Unique Participants
                </option>
                <option value="ChallengeLeaderboardPosition">
                  Challenge Leaderboard Position
                </option>
                <option value="CoreLeaderboardPosition">
                  Core Leaderboard Position
                </option>
              </Form.Select>
              {errorFor('type') && (
                <Form.Control.Feedback id="achievement-type-error" type="invalid">
                  {errorFor('type')}
                </Form.Control.Feedback>
              )}
            </Form.Group>

            <Form.Group className="mb-3" controlId="achievementRequirement">
              <Form.Label>Requirement</Form.Label>
              <Form.Control
                type="number"
                min={1}
                max={values.type === 'ScorePercentage' ? 100 : 1000}
                step={1}
                required
                isInvalid={Boolean(errorFor('requirementValue'))}
                aria-invalid={Boolean(errorFor('requirementValue'))}
                aria-describedby={errorFor('requirementValue') ? 'achievement-requirementValue-error' : undefined}
                value={values.requirementValue}
                onChange={(event) =>
                  setForm({
                    ...values,
                    requirementValue: Number(event.target.value),
                  })
                }
              />
              {errorFor('requirementValue') && (
                <Form.Control.Feedback id="achievement-requirementValue-error" type="invalid">
                  {errorFor('requirementValue')}
                </Form.Control.Feedback>
              )}
            </Form.Group>

            <Form.Group className="mb-4" controlId="achievementPoints">
              <Form.Label>Achievement Points</Form.Label>
              <Form.Select
                isInvalid={Boolean(errorFor('points'))}
                aria-invalid={Boolean(errorFor('points'))}
                aria-describedby={errorFor('points') ? 'achievement-points-error' : undefined}
                value={values.points}
                onChange={(event) =>
                  setForm({
                    ...values,
                    points: Number(event.target.value),
                  })
                }
              >
                <option value={5}>5</option>
                <option value={10}>10</option>
                <option value={15}>15</option>
                <option value={20}>20</option>
              </Form.Select>
              {errorFor('points') && (
                <Form.Control.Feedback id="achievement-points-error" type="invalid">
                  {errorFor('points')}
                </Form.Control.Feedback>
              )}
            </Form.Group>

            <div className="d-flex gap-2 pt-2">
              <Button
                type="submit"
                variant="outline-warning"
                disabled={updateMutation.isPending}
              >
                {updateMutation.isPending ? 'Saving...' : 'Save Changes'}
              </Button>

              <Link
                to="/admin/achievements"
                className="btn btn-outline-primary"
              >
                Cancel
              </Link>
            </div>
          </Form>
        </Card.Body>
      </Card>
    </Container>
  )
}

export default EditAchievementPage
