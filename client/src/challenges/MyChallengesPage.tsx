import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import {
  Alert,
  Button,
  Container,
  Spinner,
  Table,
} from 'react-bootstrap'
import { Link } from 'react-router-dom'
import { useAuth } from '../auth/AuthContext'
import ChallengeService from '../services/ChallengeService'
import './MyChallengesPage.css'
import usePageTitle from '../shared/usePageTitle'
import FlashMessage from '../shared/FlashMessage'
import PageMessage, { type PageMessageState } from '../shared/PageMessage'

type ChallengeAction =
  | 'publish'
  | 'unpublish'
  | 'change-type'

interface ActionRequest {
  id: number
  action: ChallengeAction
  successMessage: string
}

const MyChallengesPage = () => {
  usePageTitle('My Challenges')
  const queryClient = useQueryClient()
  const { user } = useAuth()
  const [pageMessage, setPageMessage] = useState<PageMessageState>(null)

  const isAdmin = user?.roles.includes('Admin') ?? false

  const {
    data: challenges = [],
    isPending,
    isError,
    error,
  } = useQuery({
    queryKey: ['my-challenges'],
    queryFn: ChallengeService.getMyChallenges,
  })

  const actionMutation = useMutation({
    mutationFn: async ({ id, action }: ActionRequest) => {
      switch (action) {
         case 'publish':
          return ChallengeService.publishChallenge(id)
        case 'unpublish':
          return ChallengeService.unpublishChallenge(id)
        case 'change-type':
          return ChallengeService.changeType(id)
      }
    },
    onSuccess: async (_result, { successMessage }) => {
      setPageMessage({ variant: 'success', text: successMessage })

      await Promise.all([
        queryClient.invalidateQueries({ queryKey: ['my-challenges'] }),
        queryClient.invalidateQueries({ queryKey: ['challenges'] }),
        queryClient.invalidateQueries({ queryKey: ['challenge'] }),
      ])
    },
    onError: (error: Error) => {
      setPageMessage({ variant: 'danger', text: error.message })
    },
  })

  // Same messages as Subapp 1.
  const handleAction = (id: number, action: ChallengeAction, isCore: boolean) => {
    const successMessages: Record<ChallengeAction, string> = {
      publish: 'Challenge published successfully.',
      unpublish: 'Challenge unpublished successfully.',
      'change-type': isCore
        ? 'Challenge type changed to Community.'
        : 'Challenge type changed to Core.',
    }

    actionMutation.mutate({ id, action, successMessage: successMessages[action] })
  }

  if (isPending) {
    return (
      <Container className="text-center mt-5" role="status">
        <Spinner animation="border" />
        <p className="mt-2">Loading your challenges...</p>
      </Container>
    )
  }

  if (isError) {
    return (
      <Container className="mt-4">
        <Alert variant="danger">
          Could not load your challenges: {error.message}
        </Alert>
      </Container>
    )
  }

  return (
    <Container className="my-challenges-page">
      <div className="my-4">
        <h1 className="fw-bold mb-1">My Challenges</h1>
        <p className="text-secondary mb-0">
          Manage your challenges, edit their content, and control
          their publication status.
        </p>
      </div>

      {/* A newer message replaces the one passed from the previous page. */}
      {pageMessage ? <PageMessage message={pageMessage} /> : <FlashMessage />}

      {challenges.length === 0 ? (
        <Alert variant="info">
          You have not created any challenges yet.
        </Alert>
      ) : (
        <div className="table-responsive">
          <Table striped className="align-middle">
            <thead>
              <tr>
                <th>Challenge</th>
                <th className="text-center">Questions</th>
                <th className="text-center">Max Points</th>
                <th className="text-center">Status</th>
                <th className="text-center">Type</th>
                <th>Actions</th>
              </tr>
            </thead>

            <tbody>
              {challenges.map((challenge) => {
                const isUpdating =
                  actionMutation.isPending &&
                  actionMutation.variables?.id === challenge.challengeId

                return (
                  <tr key={challenge.challengeId}>
                    <td>{challenge.title}</td>

                    <td className="text-center">
                      {challenge.questionCount}
                    </td>

                    <td className="text-center">
                      {challenge.maxPoints}
                    </td>

                    <td className="text-center">
                      <span
                        className={
                          challenge.isPublished
                            ? 'challenge-management-status challenge-management-status-published'
                            : 'challenge-management-status challenge-management-status-draft'
                        }
                      >
                        {challenge.isPublished ? 'Published' : 'Draft'}
                      </span>
                    </td>

                    <td className="text-center">
                      <span
                        className={
                          challenge.isCore
                            ? 'featured-badge featured-badge-core challenge-table-badge'
                            : 'featured-badge featured-badge-community challenge-table-badge'
                        }
                      >
                        {challenge.isCore ? 'CORE' : 'COMMUNITY'}
                      </span>
                    </td>

                    <td>
                      <div className="d-flex flex-nowrap gap-1 align-items-center my-challenges-actions">
                        <Link
                          to={`/challenges/${challenge.challengeId}?fromMyChallenges=true`}
                          className="btn btn-sm btn-outline-primary"
                        >
                          View
                        </Link>

                        <Link
                          to={`/challenges/${challenge.challengeId}/edit`}
                          className="btn btn-sm btn-outline-warning"
                        >
                          Edit
                        </Link>

                        <Link
                          to={`/challenges/${challenge.challengeId}/delete`}
                          className="btn btn-sm btn-outline-danger"
                        >
                          Delete
                        </Link>

                        <Button
                          size="sm"
                          variant={
                            challenge.isPublished
                              ? 'outline-secondary'
                              : 'outline-success'
                          }
                          disabled={actionMutation.isPending}
                          onClick={() =>
                            handleAction(
                              challenge.challengeId,
                              challenge.isPublished
                                ? 'unpublish'
                                : 'publish',
                              challenge.isCore
                            )
                          }
                        >
                          {isUpdating
                            ? 'Updating...'
                            : challenge.isPublished
                              ? 'Unpublish'
                              : 'Publish'}
                        </Button>

                        {isAdmin && Number(user?.userId) === challenge.createdByUserId && (
                          <Button
                            size="sm"
                            variant="outline-primary"
                            className="my-challenges-type-button change-type-button"
                            disabled={actionMutation.isPending}
                            onClick={() => handleAction(challenge.challengeId, 'change-type', challenge.isCore)}
                          >
                            Change Type
                          </Button>
                        )}
                      </div>
                    </td>
                  </tr>
                )
              })}
            </tbody>
          </Table>
        </div>
      )}

      <Link
        to="/challenges/create"
        className="btn btn-primary mt-3"
      >
        Create New Challenge
      </Link>
    </Container>
  )
}

export default MyChallengesPage
